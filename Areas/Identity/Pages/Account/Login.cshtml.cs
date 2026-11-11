using System.ComponentModel.DataAnnotations;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LojaRetro.Areas.Identity.Pages.Account
{
    // "PageModel" é o código por trás de uma Razor Page (faz o papel do Controller).
    // [AllowAnonymous]: qualquer visitante pode abrir esta página, mesmo sem estar logado.
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        // SignInManager é o serviço do Identity que confere a senha e cria o cookie de login.
        private readonly SignInManager<Usuario> _signInManager;

        public LoginModel(SignInManager<Usuario> signInManager)
        {
            _signInManager = signInManager;
        }

        // [BindProperty] liga os campos do formulário a este objeto quando o form é enviado.
        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Para onde voltar depois do login (ex.: a página que o usuário tentou abrir).
        public string? ReturnUrl { get; set; }

        // Os dados que o formulário envia. Cada atributo traz a regra de validação
        // e a mensagem (em português) que aparece quando a regra não é cumprida.
        public class InputModel
        {
            [Required(ErrorMessage = "Informe o e-mail.")]
            [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
            [Display(Name = "E-mail")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe a senha.")]
            [DataType(DataType.Password)] // faz o campo esconder os caracteres
            [Display(Name = "Senha")]
            public string Senha { get; set; } = string.Empty;

            [Display(Name = "Lembrar de mim")]
            public bool LembrarDeMim { get; set; }
        }

        // GET: roda quando a página é aberta.
        public async Task OnGetAsync(string? returnUrl = null)
        {
            // Limpa um eventual cookie de login externo pendente, para começar "do zero".
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        // POST: roda quando o usuário clica em "Entrar".
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            // Se alguma regra do InputModel falhou, mostra a página de novo com os erros.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Confere e-mail + senha. No seed e no cadastro o UserName é o próprio e-mail.
            // lockoutOnFailure: false = não bloqueia a conta após várias senhas erradas
            // (troque para true se quiser essa proteção).
            var resultado = await _signInManager.PasswordSignInAsync(
                Input.Email, Input.Senha, Input.LembrarDeMim, lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                // LocalRedirect só aceita endereços do próprio site (evita redirecionar para sites maliciosos).
                return LocalRedirect(ReturnUrl);
            }

            if (resultado.RequiresTwoFactor)
            {
                // Conta com verificação em duas etapas: segue para a tela do código.
                return RedirectToPage("./LoginWith2fa", new { ReturnUrl, RememberMe = Input.LembrarDeMim });
            }

            if (resultado.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Conta bloqueada temporariamente. Tente de novo em alguns minutos.");
                return Page();
            }

            // De propósito não dizemos QUAL dos dois está errado: isso ajudaria
            // alguém mal-intencionado a descobrir quais e-mails têm conta.
            ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
            return Page();
        }
    }
}
