using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Areas.Admin.Controllers
{
    // Pedidos de TODOS os clientes, para o admin acompanhar e mudar o status.
    [Area("Admin")]
    [Authorize(Roles = SeedDados.PerfilAdmin)]
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        // GET /Admin/Pedidos?status=Pago   (o filtro por status é opcional)
        public async Task<IActionResult> Index(string? status)
        {
            IQueryable<Pedido> consulta = _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.ItensPedido);

            if (!string.IsNullOrEmpty(status))
            {
                consulta = consulta.Where(p => p.Status == status);
            }

            ViewBag.StatusAtual = status;
            return View(await consulta.OrderByDescending(p => p.CriadoEm).ToListAsync());
        }

        // GET /Admin/Pedidos/Detalhes/5
        public async Task<IActionResult> Detalhes(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.ItensPedido)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }
            return View(pedido);
        }

        // POST /Admin/Pedidos/AlterarStatus
        [HttpPost]
        public async Task<IActionResult> AlterarStatus(int id, string status)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.ItensPedido)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            if (!StatusPedido.Todos.Contains(status))
            {
                TempData["Erro"] = "Status inválido.";
            }
            else if (pedido.Status == StatusPedido.Cancelado)
            {
                // Ao cancelar, os itens voltaram para o estoque (veja abaixo) e podem
                // ter sido vendidos de novo; por isso um pedido cancelado não "volta".
                TempData["Erro"] = "Um pedido cancelado não pode ser reaberto.";
            }
            else if (pedido.Status != status)
            {
                if (status == StatusPedido.Cancelado)
                {
                    // Cancelou: devolve as unidades ao estoque.
                    foreach (var item in pedido.ItensPedido)
                    {
                        item.Produto!.Estoque += item.Quantidade;
                    }
                }
                pedido.Status = status;
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Pedido #{pedido.Id} agora está como \"{status}\".";
            }

            return RedirectToAction(nameof(Detalhes), new { id });
        }
    }
}
