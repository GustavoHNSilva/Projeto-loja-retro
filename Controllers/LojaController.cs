using LojaRetro.Data;
using LojaRetro.Models;
using LojaRetro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Controllers
{
    // Vitrine da loja: páginas públicas, qualquer visitante pode ver.
    public class LojaController : Controller
    {
        private readonly AppDbContext _context;

        // O AppDbContext chega por "injeção de dependência": o ASP.NET cria e entrega
        // o objeto sozinho, porque ele foi registrado no Program.cs.
        public LojaController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Loja?busca=...&plataformaId=...&categoriaId=...
        // Os parâmetros vêm da URL (query string); todos são opcionais.
        public async Task<IActionResult> Index(string? busca, int? plataformaId, int? categoriaId)
        {
            // Começamos com "todos os produtos ativos" e vamos acrescentando filtros.
            // Nada vai ao banco ainda: o EF só monta o SQL e executa no ToListAsync().
            // Include = traz junto os dados relacionados (senão viriam nulos/vazios).
            IQueryable<Produto> consulta = _context.Produtos
                .Include(p => p.Plataforma)
                .Include(p => p.Categoria)
                .Include(p => p.Imagens)
                .Where(p => p.Ativo);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                // LIKE '%texto%' = nome que contém o texto em qualquer posição.
                consulta = consulta.Where(p => EF.Functions.Like(p.Nome, $"%{busca.Trim()}%"));
            }
            if (plataformaId != null)
            {
                consulta = consulta.Where(p => p.PlataformaId == plataformaId);
            }
            if (categoriaId != null)
            {
                consulta = consulta.Where(p => p.CategoriaId == categoriaId);
            }

            var modelo = new VitrineViewModel
            {
                Produtos = await consulta.OrderByDescending(p => p.CriadoEm).ToListAsync(),
                Plataformas = await _context.Plataformas.OrderBy(p => p.Nome).ToListAsync(),
                Categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync(),
                Busca = busca,
                PlataformaId = plataformaId,
                CategoriaId = categoriaId
            };
            return View(modelo);
        }

        // GET /Loja/Detalhes/5
        public async Task<IActionResult> Detalhes(int id)
        {
            var produto = await _context.Produtos
                .Include(p => p.Plataforma)
                .Include(p => p.Categoria)
                .Include(p => p.Imagens)
                .FirstOrDefaultAsync(p => p.Id == id);

            // Produto inexistente ou desativado = página não encontrada (404).
            // O admin ainda consegue ver produtos desativados, para conferir.
            if (produto == null || (!produto.Ativo && !User.IsInRole(SeedDados.PerfilAdmin)))
            {
                return NotFound();
            }
            return View(produto);
        }
    }
}
