using System.Diagnostics;
using LojaRetro.Data;
using LojaRetro.Models;
using LojaRetro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Página inicial: reúne categorias, plataformas e os destaques de consoles e jogos.
        public async Task<IActionResult> Index()
        {
            var modelo = new HomeViewModel
            {
                Categorias = await _context.Categorias.OrderBy(c => c.Id).ToListAsync(),

                // Select(...) monta só o que precisamos (Id, Nome e a contagem); o EF traduz
                // o Count() para um COUNT no SQL, sem trazer os produtos para a memória.
                Plataformas = await _context.Plataformas
                    .OrderBy(p => p.Id)
                    .Select(p => new PlataformaResumo(p.Id, p.Nome, p.Produtos.Count(x => x.Ativo)))
                    .ToListAsync(),

                Consoles = await ProdutosRecentesAsync("Console", 4),
                Jogos = await ProdutosRecentesAsync("Jogo", 4),

                TotalProdutos = await _context.Produtos.CountAsync(p => p.Ativo),
                // (int?) faz a soma devolver null (e não erro) quando não há produtos.
                TotalUnidades = await _context.Produtos.Where(p => p.Ativo).SumAsync(p => (int?)p.Estoque) ?? 0
            };

            return View(modelo);
        }

        // Os produtos ativos mais novos de uma categoria (pelo nome), com plataforma e fotos.
        private Task<List<Produto>> ProdutosRecentesAsync(string categoria, int quantidade) =>
            _context.Produtos
                .Include(p => p.Plataforma)
                .Include(p => p.Categoria) // o cartão usa a categoria para escolher o desenho
                .Include(p => p.Imagens)
                .Where(p => p.Ativo && p.Categoria!.Nome == categoria)
                .OrderByDescending(p => p.CriadoEm)
                .Take(quantidade)
                .ToListAsync();

        public IActionResult Privacy()
        {
            return View();
        }

        // Tela para erros HTTP sem corpo (ligada em Program.cs por UseStatusCodePagesWithReExecute).
        // 404 = "GAME OVER" com contagem regressiva; os demais códigos usam a tela de erro genérica.
        // [Route] cria a URL /erro/{codigo} (o "int" só aceita números).
        [Route("erro/{codigo:int}")]
        public IActionResult CodigoStatus(int codigo)
        {
            if (codigo == 404)
            {
                return View("GameOver");
            }
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Página de erro genérica (usada fora do ambiente de desenvolvimento).
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
