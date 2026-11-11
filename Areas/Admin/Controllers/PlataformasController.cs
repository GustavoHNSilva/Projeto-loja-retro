using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Areas.Admin.Controllers
{
    // Cadastro de plataformas: uma tela só, com lista, inclusão, renomear e excluir.
    [Area("Admin")]
    [Authorize(Roles = SeedDados.PerfilAdmin)]
    public class PlataformasController : Controller
    {
        private readonly AppDbContext _context;

        public PlataformasController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Admin/Plataformas
        public async Task<IActionResult> Index()
        {
            // Include(Produtos) para a tela mostrar quantos produtos cada plataforma tem.
            var lista = await _context.Plataformas
                .Include(x => x.Produtos)
                .OrderBy(x => x.Nome)
                .ToListAsync();
            return View(lista);
        }

        // POST /Admin/Plataformas/Criar
        [HttpPost]
        public async Task<IActionResult> Criar(string? nome)
        {
            nome = nome?.Trim();
            if (await NomeValidoAsync(nome, idAtual: 0))
            {
                _context.Plataformas.Add(new Plataforma { Nome = nome! });
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Plataforma \"{nome}\" criada.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Plataformas/Renomear
        [HttpPost]
        public async Task<IActionResult> Renomear(int id, string? nome)
        {
            var item = await _context.Plataformas.FindAsync(id);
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

        // POST /Admin/Plataformas/Excluir
        [HttpPost]
        public async Task<IActionResult> Excluir(int id)
        {
            var item = await _context.Plataformas.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            // O banco já bloquearia (DeleteBehavior.Restrict no AppDbContext);
            // conferimos antes para mostrar uma mensagem amigável em vez de um erro.
            if (await _context.Produtos.AnyAsync(p => p.PlataformaId == id))
            {
                TempData["Erro"] = $"\"{item.Nome}\" tem produtos cadastrados e não pode ser excluída.";
            }
            else
            {
                _context.Plataformas.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"\"{item.Nome}\" excluída.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Confere o nome: obrigatório, tamanho máximo e sem repetir um nome que já existe.
        // Devolve true se está tudo certo; senão, deixa o recado de erro no TempData.
        private async Task<bool> NomeValidoAsync(string? nome, int idAtual)
        {
            if (string.IsNullOrWhiteSpace(nome) || nome.Length > 60)
            {
                TempData["Erro"] = "Informe um nome com até 60 caracteres.";
                return false;
            }
            if (await _context.Plataformas.AnyAsync(x => x.Nome == nome && x.Id != idAtual))
            {
                TempData["Erro"] = $"Já existe uma plataforma chamada \"{nome}\".";
                return false;
            }
            return true;
        }
    }
}
