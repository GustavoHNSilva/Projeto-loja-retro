using LojaRetro.Data;
using LojaRetro.Models;
using LojaRetro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Areas.Admin.Controllers
{
    // Cadastro de produtos (o famoso CRUD: criar, listar, editar, excluir) + fotos.
    [Area("Admin")]
    [Authorize(Roles = SeedDados.PerfilAdmin)]
    public class ProdutosController : Controller
    {
        // Regras para as fotos enviadas.
        private static readonly string[] ExtensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long TamanhoMaximo = 2 * 1024 * 1024; // 2 MB em bytes

        private readonly AppDbContext _context;
        // IWebHostEnvironment informa onde fica a pasta wwwroot no disco.
        private readonly IWebHostEnvironment _ambiente;

        public ProdutosController(AppDbContext context, IWebHostEnvironment ambiente)
        {
            _context = context;
            _ambiente = ambiente;
        }

        // GET /Admin/Produtos
        public async Task<IActionResult> Index()
        {
            var produtos = await _context.Produtos
                .Include(p => p.Plataforma)
                .Include(p => p.Categoria)
                .Include(p => p.Imagens)
                .OrderBy(p => p.Nome)
                .ToListAsync();
            return View(produtos);
        }

        // GET /Admin/Produtos/Criar
        public async Task<IActionResult> Criar()
        {
            var modelo = new ProdutoFormViewModel();
            await PreencherListasAsync(modelo);
            // Criar e Editar usam a mesma view ("Formulario").
            return View("Formulario", modelo);
        }

        // POST /Admin/Produtos/Criar
        [HttpPost]
        public async Task<IActionResult> Criar(ProdutoFormViewModel modelo)
        {
            ValidarFormulario(modelo);
            if (!ModelState.IsValid)
            {
                await PreencherListasAsync(modelo);
                return View("Formulario", modelo);
            }

            var produto = new Produto();
            CopiarCampos(modelo, produto);
            await SalvarImagensAsync(produto, modelo.NovasImagens);

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Produto \"{produto.Nome}\" cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Produtos/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var produto = await _context.Produtos.Include(p => p.Imagens).FirstOrDefaultAsync(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }

            var modelo = new ProdutoFormViewModel
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                Estoque = produto.Estoque,
                Condicao = produto.Condicao,
                Raridade = produto.Raridade,
                Ativo = produto.Ativo,
                PlataformaId = produto.PlataformaId,
                CategoriaId = produto.CategoriaId,
                Imagens = produto.Imagens
            };
            await PreencherListasAsync(modelo);
            return View("Formulario", modelo);
        }

        // POST /Admin/Produtos/Editar/5
        [HttpPost]
        public async Task<IActionResult> Editar(int id, ProdutoFormViewModel modelo)
        {
            var produto = await _context.Produtos.Include(p => p.Imagens).FirstOrDefaultAsync(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }

            ValidarFormulario(modelo);
            if (!ModelState.IsValid)
            {
                modelo.Id = id;
                modelo.Imagens = produto.Imagens;
                await PreencherListasAsync(modelo);
                return View("Formulario", modelo);
            }

            // "produto" veio do banco, então o EF está "rastreando" o objeto:
            // basta mudar as propriedades e chamar SaveChanges para gerar o UPDATE.
            CopiarCampos(modelo, produto);
            await SalvarImagensAsync(produto, modelo.NovasImagens);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Produto \"{produto.Nome}\" atualizado.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Produtos/Excluir/5
        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            var produto = await _context.Produtos.Include(p => p.Imagens).FirstOrDefaultAsync(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }

            // Produto que já foi vendido não pode sumir do banco (os pedidos antigos
            // apontam para ele). Nesse caso só desativamos: ele sai da loja e pronto.
            if (await _context.ItensPedido.AnyAsync(i => i.ProdutoId == id))
            {
                produto.Ativo = false;
                await _context.SaveChangesAsync();
                TempData["Erro"] = $"\"{produto.Nome}\" já aparece em pedidos, então foi apenas desativado.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var imagem in produto.Imagens)
            {
                ApagarArquivo(imagem);
            }
            _context.Produtos.Remove(produto); // as linhas de ImagemProduto vão junto (cascade)
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Produto \"{produto.Nome}\" excluído.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Produtos/RemoverImagem  (botão em cada foto do formulário de edição)
        [HttpPost]
        public async Task<IActionResult> RemoverImagem(int imagemId)
        {
            var imagem = await _context.ImagensProduto.FindAsync(imagemId);
            if (imagem == null)
            {
                return NotFound();
            }

            ApagarArquivo(imagem);
            _context.ImagensProduto.Remove(imagem);
            await _context.SaveChangesAsync();

            // Se a foto removida era a principal, promove outra para o lugar dela.
            if (imagem.Principal)
            {
                var outra = await _context.ImagensProduto.FirstOrDefaultAsync(i => i.ProdutoId == imagem.ProdutoId);
                if (outra != null)
                {
                    outra.Principal = true;
                    await _context.SaveChangesAsync();
                }
            }

            TempData["Sucesso"] = "Foto removida.";
            return RedirectToAction(nameof(Editar), new { id = imagem.ProdutoId });
        }

        // POST /Admin/Produtos/DefinirPrincipal  (escolhe a foto de capa)
        [HttpPost]
        public async Task<IActionResult> DefinirPrincipal(int imagemId)
        {
            var imagem = await _context.ImagensProduto.FindAsync(imagemId);
            if (imagem == null)
            {
                return NotFound();
            }

            // Só uma foto pode ser a principal: marca a escolhida e desmarca as outras.
            var imagens = await _context.ImagensProduto.Where(i => i.ProdutoId == imagem.ProdutoId).ToListAsync();
            foreach (var i in imagens)
            {
                i.Principal = i.Id == imagemId;
            }
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Foto de capa alterada.";
            return RedirectToAction(nameof(Editar), new { id = imagem.ProdutoId });
        }

        // ---------------------------------------------------------------
        // Métodos auxiliares (private = só este controller usa)
        // ---------------------------------------------------------------

        // Carrega as opções dos <select> de plataforma e categoria.
        private async Task PreencherListasAsync(ProdutoFormViewModel modelo)
        {
            modelo.Plataformas = await _context.Plataformas.OrderBy(p => p.Nome).ToListAsync();
            modelo.Categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
        }

        // Passa os valores do formulário para o produto.
        private static void CopiarCampos(ProdutoFormViewModel modelo, Produto produto)
        {
            produto.Nome = modelo.Nome.Trim();
            produto.Descricao = string.IsNullOrWhiteSpace(modelo.Descricao) ? null : modelo.Descricao.Trim();
            // O ".Value" é seguro aqui: o [Required] já garantiu que não são nulos.
            produto.Preco = modelo.Preco!.Value;
            produto.Estoque = modelo.Estoque!.Value;
            produto.Condicao = modelo.Condicao;
            produto.Raridade = modelo.Raridade;
            produto.Ativo = modelo.Ativo;
            produto.PlataformaId = modelo.PlataformaId!.Value;
            produto.CategoriaId = modelo.CategoriaId!.Value;
        }

        // Regras que os atributos do ViewModel não cobrem: condição válida e
        // tipo/tamanho de cada foto. Se algo estiver errado, registra o erro no
        // ModelState (e o formulário volta com a mensagem).
        private void ValidarFormulario(ProdutoFormViewModel modelo)
        {
            if (!CondicaoProduto.Todas.Contains(modelo.Condicao))
            {
                ModelState.AddModelError(nameof(modelo.Condicao), "Escolha uma condição válida.");
            }

            if (!RaridadeProduto.Todas.Contains(modelo.Raridade))
            {
                ModelState.AddModelError(nameof(modelo.Raridade), "Escolha uma raridade válida.");
            }

            foreach (var arquivo in modelo.NovasImagens)
            {
                var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
                if (!ExtensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError(nameof(modelo.NovasImagens),
                        $"\"{arquivo.FileName}\": tipo não aceito. Use JPG, PNG, WEBP ou GIF.");
                }
                else if (arquivo.Length > TamanhoMaximo)
                {
                    ModelState.AddModelError(nameof(modelo.NovasImagens),
                        $"\"{arquivo.FileName}\": o arquivo passa de 2 MB.");
                }
            }
        }

        // Grava os arquivos em wwwroot/img/produtos e cria as linhas de ImagemProduto.
        // No banco fica só o CAMINHO; a imagem em si fica na pasta.
        private async Task SalvarImagensAsync(Produto produto, List<IFormFile> arquivos)
        {
            var pasta = Path.Combine(_ambiente.WebRootPath, "img", "produtos");
            Directory.CreateDirectory(pasta); // cria a pasta se ainda não existir

            var jaTemPrincipal = produto.Imagens.Any(i => i.Principal);
            foreach (var arquivo in arquivos)
            {
                // Nunca usamos o nome original do arquivo: geramos um nome único (GUID).
                // Isso evita que duas fotos "capa.jpg" se sobrescrevam e também
                // impede nomes maliciosos (ex.: "../../algo").
                var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
                var nome = $"{Guid.NewGuid():N}{extensao}";

                await using (var destino = System.IO.File.Create(Path.Combine(pasta, nome)))
                {
                    await arquivo.CopyToAsync(destino);
                }

                produto.Imagens.Add(new ImagemProduto
                {
                    Caminho = $"/img/produtos/{nome}",
                    Principal = !jaTemPrincipal // a primeira foto do produto vira a capa
                });
                jaTemPrincipal = true;
            }
        }

        // Apaga do disco o arquivo de uma imagem.
        private void ApagarArquivo(ImagemProduto imagem)
        {
            // Path.GetFileName garante que só mexemos dentro de img/produtos.
            var caminho = Path.Combine(_ambiente.WebRootPath, "img", "produtos", Path.GetFileName(imagem.Caminho));
            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }
    }
}
