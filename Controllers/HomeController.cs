using System.Diagnostics;
using LojaRetro.Data;
using LojaRetro.Models;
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

        // Página inicial: envia as categorias para a view montar os cartões "Selecione a fase".
        public async Task<IActionResult> Index()
        {
            var categorias = await _context.Categorias.OrderBy(c => c.Id).ToListAsync();
            return View(categorias);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Página de erro genérica (usada fora do ambiente de desenvolvimento).
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
