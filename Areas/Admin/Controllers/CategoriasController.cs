using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Areas.Admin.Controllers
{
    // Cadastro de categorias: uma tela só, com lista, inclusão, renomear e excluir.
    [Area("Admin")]
    [Authorize(Roles = SeedDados.PerfilAdmin)]
    public class CategoriasController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Admin/Categorias
        public async Task<IActionResult> Index()
        {
            // Include(Produtos) para a tela mostrar quantos produtos cada categoria tem.
            var lista = await _context.Categorias
                .Include(x => x.Produtos)
                .OrderBy(x => x.Nome)
                .ToListAsync();
            return View(lista);
        }

        // POST /Admin/Categorias/Criar
        [HttpPost]
        public async Task<IActionResult> Criar(string? nome)
        {
            nome = nome?.Trim();
            if (await NomeValidoAsync(nome, idAtual: 0))
            {
                _context.Categorias.Add(new Categoria { Nome = nome! });
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Categoria \"{nome}\" criada.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Categorias/Renomear
        [HttpPost]
        public async Task<IActionResult> Renomear(int id, string? nome)
        {
            var item = await _context.Categorias.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            nome = nome?.Trim();
            if (await NomeValidoAsync(nome, idAtual: id))
            {
                item.Nome = nome!;
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Nome alterado.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Categorias/Excluir
        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            var item = await _context.Categorias.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            // O banco já bloquearia (DeleteBehavior.Restrict no AppDbContext);
            // conferimos antes para mostrar uma mensagem amigável em vez de um erro.
            if (await _context.Produtos.AnyAsync(p => p.CategoriaId == id))
            {
                TempData["Erro"] = $"\"{item.Nome}\" tem produtos cadastrados e não pode ser excluída.";
            }
            else
            {
                _context.Categorias.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"\"{item.Nome}\" excluída.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Confere o nome: obrigatório, tamanho máximo e sem repetir um nome que já existe.
        // Devolve true se está tudo certo; senão, deixa o recado de erro no TempData.
        private async Task<bool> NomeValidoAsync(string? nome, int idAtual)
        {
            if (string.IsNullOrWhiteSpace(nome) || nome.Length > 40)
            {
                TempData["Erro"] = "Informe um nome com até 40 caracteres.";
                return false;
            }
            if (await _context.Categorias.AnyAsync(x => x.Nome == nome && x.Id != idAtual))
            {
                TempData["Erro"] = $"Já existe uma categoria chamada \"{nome}\".";
                return false;
            }
            return true;
        }
    }
}
