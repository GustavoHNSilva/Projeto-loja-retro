using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Areas.Admin.Controllers
{
    // [Area("Admin")]: este controller pertence à área Admin (URL começa com /Admin).
    // [Authorize(Roles = "Admin")]: só usuários com o perfil Admin entram;
    // um cliente comum que tentar abrir recebe "acesso negado".
    [Area("Admin")]
    [Authorize(Roles = SeedDados.PerfilAdmin)]
    public class PainelController : Controller
    {
        private readonly AppDbContext _context;

        public PainelController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Admin  -> números gerais da loja.
        public async Task<IActionResult> Index()
        {
            // ViewBag é uma "sacola" para mandar valores soltos para a view.
            ViewBag.ProdutosAtivos = await _context.Produtos.CountAsync(p => p.Ativo);
            ViewBag.Esgotados = await _context.Produtos.CountAsync(p => p.Ativo && p.Estoque < 1);
            ViewBag.Aguardando = await _context.Pedidos.CountAsync(p => p.Status == StatusPedido.AguardandoPagamento);
            ViewBag.ParaEnviar = await _context.Pedidos.CountAsync(p => p.Status == StatusPedido.Pago);
            return View();
        }
    }
}
