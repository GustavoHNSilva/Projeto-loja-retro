using System.ComponentModel.DataAnnotations;
using LojaRetro.Data;
using LojaRetro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LojaRetro.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        // UserManager cria e altera usuários; SignInManager faz o login.
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;

        public RegisterModel(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        // Campos do formulário de cadastro, com as regras e mensagens em português.
        // Nas mensagens, {0} é o nome do campo, {1} e {2} são os valores da regra.
        public class InputModel
        {
            [Required(ErrorMessage = "Informe o seu nome completo.")]
            [StringLength(120, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
            [Display(Name = "Nome completo")]
            public string NomeCompleto { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe o e-mail.")]
            [EmailAddress(ErrorMessage = "Digite um e-mail válido.")]
            [Display(Name = "E-mail")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Informe a senha.")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres.")]
            [DataType(DataType.Password)]
            [Display(Name = "Senha")]
            public string Senha { get; set; } = string.Empty;

            // [Compare] exige que este campo seja igual ao campo Senha.
            [Required(ErrorMessage = "Repita a senha.")]
            [DataType(DataType.Password)]
            [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
            [Display(Name = "Confirmar senha")]
            public string ConfirmarSenha { get; set; } = string.Empty;
        }

        // GET: abre a página.
        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        // POST: roda quando o usuário clica em "Cadastrar".
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var usuario = new Usuario
            {
                UserName = Input.Email, // o login é feito pelo e-mail
                Email = Input.Email,
                NomeCompleto = Input.NomeCompleto
            };

            // CreateAsync valida a senha (regras do Identity) e grava o usuário com a senha em hash.
            var resultado = await _userManager.CreateAsync(usuario, Input.Senha);

            if (resultado.Succeeded)
            {
                // Todo mundo que se cadastra pelo site entra como "Cliente".
                await _userManager.AddToRoleAsync(usuario, SeedDados.PerfilCliente);

                // Já deixa a pessoa logada (isPersistent: false = o login acaba ao fechar o navegador).
                await _signInManager.SignInAsync(usuario, isPersistent: false);
                return LocalRedirect(ReturnUrl);
            }

            // Se deu errado (e-mail já usado, senha fraca...), mostra cada motivo no formulário.
            // Os textos vêm em português da classe Servicos/ErrosIdentityPtBr.cs.
            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, erro.Description);
            }
            return Page();
        }
    }
}
