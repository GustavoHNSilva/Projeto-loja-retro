using LojaRetro.Data;
using LojaRetro.Models;
using LojaRetro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Controllers
{
    // Finalização da compra e histórico de pedidos do cliente logado.
    [Authorize]
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public PedidosController(AppDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string UsuarioId => _userManager.GetUserId(User)!;

        // Itens do carrinho do usuário, já com os produtos e as fotos.
        private Task<List<ItemCarrinho>> ObterItensAsync() =>
            _context.ItensCarrinho
                .Include(i => i.Produto)
                    .ThenInclude(p => p!.Imagens)
                .Where(i => i.Carrinho!.UsuarioId == UsuarioId)
                .ToListAsync();

        private Task<List<Endereco>> ObterEnderecosAsync() =>
            _context.Enderecos.Where(e => e.UsuarioId == UsuarioId).ToListAsync();

        // GET /Pedidos  ("Meus pedidos")
        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.ItensPedido)
                .Where(p => p.UsuarioId == UsuarioId)
                .OrderByDescending(p => p.CriadoEm)
                .ToListAsync();
            return View(pedidos);
        }

        // GET /Pedidos/Detalhes/5
        public async Task<IActionResult> Detalhes(int id)
        {
            // O filtro por UsuarioId impede ver o pedido de outra pessoa trocando o número na URL.
            var pedido = await _context.Pedidos
                .Include(p => p.ItensPedido)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == UsuarioId);

            if (pedido == null)
            {
                return NotFound();
            }
            return View(pedido);
        }

        // GET /Pedidos/Finalizar  (tela de conferência antes de fechar a compra)
        public async Task<IActionResult> Finalizar()
        {
            var itens = await ObterItensAsync();
            if (itens.Count == 0)
            {
                TempData["Erro"] = "Seu carrinho está vazio.";
                return RedirectToAction("Index", "Carrinho");
            }

            var enderecos = await ObterEnderecosAsync();
            var modelo = new FinalizarPedidoViewModel
            {
                Itens = itens,
                Enderecos = enderecos,
                // Já deixa marcado o primeiro endereço salvo, se houver.
                EnderecoId = enderecos.FirstOrDefault()?.Id
            };
            await AplicarVidaExtraAsync(modelo);
            return View(modelo);
        }

        // ---------------------------------------------------------------
        // Cupom "VIDA EXTRA": 10% de desconto na PRIMEIRA compra de cada usuário.
        // É aplicado automaticamente (sem digitar código). "Primeira compra" = o usuário
        // ainda não tem nenhum pedido (nem cancelado, para ninguém repetir o cupom).
        // ---------------------------------------------------------------
        private const string NomeCupomVidaExtra = "VIDA EXTRA";
        private const decimal PercentualVidaExtra = 0.10m;

        private async Task AplicarVidaExtraAsync(FinalizarPedidoViewModel modelo)
        {
            if (!await _context.Pedidos.AnyAsync(p => p.UsuarioId == UsuarioId))
            {
                modelo.Cupom = NomeCupomVidaExtra;
                modelo.Desconto = Math.Round(modelo.Subtotal * PercentualVidaExtra, 2);
            }
        }

        // POST /Pedidos/Finalizar  (botão "Confirmar pedido")
        [HttpPost]
        public async Task<IActionResult> Finalizar(FinalizarPedidoViewModel modelo)
        {
            // As listas não vêm no formulário; buscamos de novo no banco.
            // (Nunca confie em preço ou quantidade enviados pelo navegador!)
            modelo.Itens = await ObterItensAsync();
            modelo.Enderecos = await ObterEnderecosAsync();
            // O desconto é SEMPRE recalculado aqui no servidor; nada vem do formulário.
            await AplicarVidaExtraAsync(modelo);

            if (modelo.Itens.Count == 0)
            {
                TempData["Erro"] = "Seu carrinho está vazio.";
                return RedirectToAction("Index", "Carrinho");
            }

            // ----- 1. Confere o estoque de cada item -----
            foreach (var item in modelo.Itens)
            {
                var produto = item.Produto!;
                if (!produto.Ativo || produto.Estoque < item.Quantidade)
                {
                    TempData["Erro"] = $"\"{produto.Nome}\" não tem mais {item.Quantidade} unidade(s) disponível(is). Ajuste o carrinho.";
                    return RedirectToAction("Index", "Carrinho");
                }
            }

            // ----- 2. Descobre o endereço de entrega -----
            Endereco? endereco;
            if (modelo.EnderecoId != null)
            {
                // Endereço salvo: os campos de "endereço novo" não importam, então
                // descartamos qualquer erro de validação que tenha vindo deles.
                foreach (var campo in new[] { nameof(modelo.Cep), nameof(modelo.Rua), nameof(modelo.Numero),
                                              nameof(modelo.Complemento), nameof(modelo.Cidade), nameof(modelo.Estado) })
                {
                    ModelState.Remove(campo);
                }

                // Precisa ser um endereço do próprio usuário.
                endereco = modelo.Enderecos.FirstOrDefault(e => e.Id == modelo.EnderecoId);
                if (endereco == null)
                {
                    ModelState.AddModelError(nameof(modelo.EnderecoId), "Escolha um endereço válido.");
                }
            }
            else
            {
                // Endereço novo: aqui os campos passam a ser obrigatórios.
                if (string.IsNullOrWhiteSpace(modelo.Cep)) ModelState.AddModelError(nameof(modelo.Cep), "Informe o CEP.");
                if (string.IsNullOrWhiteSpace(modelo.Rua)) ModelState.AddModelError(nameof(modelo.Rua), "Informe a rua.");
                if (string.IsNullOrWhiteSpace(modelo.Numero)) ModelState.AddModelError(nameof(modelo.Numero), "Informe o número.");
                if (string.IsNullOrWhiteSpace(modelo.Cidade)) ModelState.AddModelError(nameof(modelo.Cidade), "Informe a cidade.");
                if (string.IsNullOrWhiteSpace(modelo.Estado)) ModelState.AddModelError(nameof(modelo.Estado), "Informe o estado.");

                endereco = new Endereco
                {
                    Cep = modelo.Cep?.Trim() ?? "",
                    Rua = modelo.Rua?.Trim() ?? "",
                    Numero = modelo.Numero?.Trim() ?? "",
                    Complemento = string.IsNullOrWhiteSpace(modelo.Complemento) ? null : modelo.Complemento.Trim(),
                    Cidade = modelo.Cidade?.Trim() ?? "",
                    Estado = modelo.Estado?.Trim().ToUpperInvariant() ?? "",
                    UsuarioId = UsuarioId
                };
            }

            if (!ModelState.IsValid || endereco == null)
            {
                return View(modelo); // mostra a tela de novo, com os erros
            }

            if (endereco.Id == 0)
            {
                // Guarda o endereço novo para as próximas compras.
                _context.Enderecos.Add(endereco);
            }

            // ----- 3. Monta o pedido -----
            var complemento = endereco.Complemento == null ? "" : $" ({endereco.Complemento})";
            var pedido = new Pedido
            {
                UsuarioId = UsuarioId,
                // Cópia em texto: o pedido não muda se o endereço for editado depois.
                EnderecoEntrega = $"{endereco.Rua}, {endereco.Numero}{complemento} - {endereco.Cidade}/{endereco.Estado} - CEP {endereco.Cep}"
            };

            foreach (var item in modelo.Itens)
            {
                var produto = item.Produto!;
                pedido.ItensPedido.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco // preço "congelado" neste momento
                });
                produto.Estoque -= item.Quantidade; // dá baixa no estoque
            }
            var subtotal = pedido.ItensPedido.Sum(i => i.Quantidade * i.PrecoUnitario);
            pedido.Cupom = modelo.Cupom;
            pedido.Desconto = modelo.Desconto;
            pedido.Total = subtotal - pedido.Desconto;

            _context.Pedidos.Add(pedido);
            _context.ItensCarrinho.RemoveRange(modelo.Itens); // esvazia o carrinho

            // Um único SaveChanges = uma única transação: ou grava TUDO
            // (pedido, itens, estoque, carrinho vazio) ou não grava nada.
            await _context.SaveChangesAsync();

            // Faz a tela de detalhes mostrar o banner "FASE COMPLETA!" (só nesta visita).
            TempData["FaseCompleta"] = true;
            return RedirectToAction(nameof(Detalhes), new { id = pedido.Id });
        }
    }
}
