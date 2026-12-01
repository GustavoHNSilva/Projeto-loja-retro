using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Controllers
{
    // [Authorize] na classe: todas as actions exigem login.
    // Quem não está logado é mandado para a tela de login automaticamente.
    [Authorize]
    public class CarrinhoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public CarrinhoController(AppDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Id do usuário logado (vem do cookie de login).
        private string UsuarioId => _userManager.GetUserId(User)!;

        // Busca o carrinho do usuário com os itens e produtos; se ainda não existe, cria.
        private async Task<Carrinho> ObterCarrinhoAsync()
        {
            var carrinho = await _context.Carrinhos
                .Include(c => c.ItensCarrinho)
                    .ThenInclude(i => i.Produto)
                        .ThenInclude(p => p!.Imagens)
                // Plataforma e Categoria: a tela usa para escolher o desenho do item sem foto.
                .Include(c => c.ItensCarrinho)
                    .ThenInclude(i => i.Produto)
                        .ThenInclude(p => p!.Plataforma)
                .Include(c => c.ItensCarrinho)
                    .ThenInclude(i => i.Produto)
                        .ThenInclude(p => p!.Categoria)
                .FirstOrDefaultAsync(c => c.UsuarioId == UsuarioId);

            if (carrinho == null)
            {
                carrinho = new Carrinho { UsuarioId = UsuarioId };
                _context.Carrinhos.Add(carrinho);
                await _context.SaveChangesAsync();
            }
            return carrinho;
        }

        // GET /Carrinho
        public async Task<IActionResult> Index()
        {
            // Avisa na tela se o cupom "VIDA EXTRA" (10% na primeira compra) ainda está disponível.
            ViewBag.VidaExtra = !await _context.Pedidos.AnyAsync(p => p.UsuarioId == UsuarioId);
            return View(await ObterCarrinhoAsync());
        }

        // POST /Carrinho/Adicionar  (botão "Adicionar ao carrinho" da página do produto)
        // [HttpPost]: só aceita envio de formulário. Ações que ALTERAM dados nunca devem
        // ser GET, senão um simples link (ou o Google indexando) mudaria o carrinho.
        [HttpPost]
        public async Task<IActionResult> Adicionar(int produtoId, int quantidade = 1)
        {
            var produto = await _context.Produtos.FindAsync(produtoId);
            if (produto == null || !produto.Ativo)
            {
                return NotFound();
            }

            var carrinho = await ObterCarrinhoAsync();
            var item = carrinho.ItensCarrinho.FirstOrDefault(i => i.ProdutoId == produtoId);

            // Quantidade final = o que já estava no carrinho + o que foi pedido agora,
            // sem deixar passar do estoque nem ficar abaixo de 1.
            var desejada = (item?.Quantidade ?? 0) + Math.Max(1, quantidade);
            var permitida = Math.Min(desejada, produto.Estoque);

            if (permitida < 1)
            {
                TempData["Erro"] = $"\"{produto.Nome}\" está esgotado.";
                return RedirectToAction("Detalhes", "Loja", new { id = produtoId });
            }

            if (item == null)
            {
                carrinho.ItensCarrinho.Add(new ItemCarrinho { ProdutoId = produtoId, Quantidade = permitida });
            }
            else
            {
                item.Quantidade = permitida;
            }
            await _context.SaveChangesAsync();

            // TempData guarda um recado que sobrevive a UM redirecionamento;
            // quem mostra é a partial Views/Shared/_Mensagens.cshtml.
            TempData[permitida < desejada ? "Erro" : "Sucesso"] = permitida < desejada
                ? $"Só há {produto.Estoque} unidade(s) de \"{produto.Nome}\" em estoque; ajustamos a quantidade."
                : $"\"{produto.Nome}\" foi para o carrinho.";

            // Padrão PRG (Post-Redirect-Get): depois de um POST, redirecionamos.
            // Assim, apertar F5 não reenvia o formulário.
            return RedirectToAction(nameof(Index));
        }

        // POST /Carrinho/Atualizar  (muda a quantidade de um item)
        [HttpPost]
        public async Task<IActionResult> Atualizar(int itemId, int quantidade)
        {
            var carrinho = await ObterCarrinhoAsync();
            // Procuramos o item DENTRO do carrinho do usuário logado: assim ninguém
            // consegue mexer no carrinho de outra pessoa trocando o id no formulário.
            var item = carrinho.ItensCarrinho.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                return NotFound();
            }

            if (quantidade < 1)
            {
                _context.ItensCarrinho.Remove(item);
            }
            else
            {
                var estoque = item.Produto?.Estoque ?? 0;
                if (quantidade > estoque)
                {
                    TempData["Erro"] = $"Só há {estoque} unidade(s) de \"{item.Produto?.Nome}\" em estoque.";
                    quantidade = estoque;
                }
                if (quantidade < 1)
                {
                    _context.ItensCarrinho.Remove(item);
                }
                else
                {
                    item.Quantidade = quantidade;
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST /Carrinho/Remover
        [HttpPost]
        public async Task<IActionResult> Remover(int itemId)
        {
            var carrinho = await ObterCarrinhoAsync();
            var item = carrinho.ItensCarrinho.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                _context.ItensCarrinho.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Item removido do carrinho.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
