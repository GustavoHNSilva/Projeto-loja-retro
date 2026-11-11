using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.ViewComponents
{
    // "View Component" é um pedacinho de tela com lógica própria, que pode ser usado
    // em qualquer view. Este devolve quantas unidades há no carrinho do usuário logado.
    // Uso (no _Layout): @await Component.InvokeAsync("ContadorCarrinho")
    // Serve para o layout mostrar o número sem cada controller ter que calculá-lo.
    public class ContadorCarrinhoViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public ContadorCarrinhoViewComponent(AppDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var quantidade = 0;
            if (UserClaimsPrincipal.Identity?.IsAuthenticated == true)
            {
                var usuarioId = _userManager.GetUserId(UserClaimsPrincipal);
                // (int?) faz a soma devolver null (e não erro) quando o carrinho está vazio.
                quantidade = await _context.ItensCarrinho
                    .Where(i => i.Carrinho!.UsuarioId == usuarioId)
                    .SumAsync(i => (int?)i.Quantidade) ?? 0;
            }
            // "00" = sempre dois dígitos, como contador de fliperama: 00, 03, 12...
            return Content(quantidade.ToString("00"));
        }
    }
}
