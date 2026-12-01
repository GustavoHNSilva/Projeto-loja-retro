using System.Globalization;
using LojaRetro.Data;
using LojaRetro.Models;
using LojaRetro.Servicos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// O "builder" monta a aplicação: aqui registramos os serviços (injeção de dependência).
var builder = WebApplication.CreateBuilder(args);

// ----- Banco de dados -----
// Lê a connection string "Padrao" do appsettings.json e diz ao EF para usar SQLite.
var connectionString = builder.Configuration.GetConnectionString("Padrao")
    ?? throw new InvalidOperationException("Connection string 'Padrao' não encontrada.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// ----- Identity (login/cadastro) -----
// AddDefaultIdentity já traz as telas prontas de Login, Registro, Esqueci a senha etc.
// (elas vêm do pacote Microsoft.AspNetCore.Identity.UI como Razor Pages).
builder.Services.AddDefaultIdentity<Usuario>(options =>
    {
        // Sem serviço de e-mail configurado ainda, então não exigimos confirmação de conta.
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()                    // habilita perfis (Admin, Cliente)
    .AddErrorDescriber<ErrosIdentityPtBr>()      // mensagens de erro do Identity em português
    .AddEntityFrameworkStores<AppDbContext>();   // guarda usuários/perfis no nosso banco

// MVC: Controllers + Views.
builder.Services.AddControllersWithViews(options =>
{
    // Proteção contra CSRF: todo formulário POST precisa trazer o "token antifalsificação"
    // (o <form method="post"> das views já inclui esse token sozinho). Com este filtro
    // global não é preciso repetir [ValidateAntiForgeryToken] em cada action.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Mensagens em português para quando o valor digitado não combina com o tipo do campo.
    var mensagens = options.ModelBindingMessageProvider;
    mensagens.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
    mensagens.SetValueMustNotBeNullAccessor(campo => $"Preencha o campo {campo}.");
});

var app = builder.Build();

// ----- Seed -----
// Cria um "escopo" temporário só para pegar os serviços (DbContext, UserManager...)
// e rodar o seed antes de a aplicação começar a atender requisições.
using (var scope = app.Services.CreateScope())
{
    await SeedDados.InicializarAsync(scope.ServiceProvider);
}

// ----- Pipeline HTTP -----
// Cada "Use..." é uma etapa por onde toda requisição passa, NA ORDEM em que aparecem.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();      // serve arquivos de wwwroot (css, js, img/produtos...)

// Páginas de erro bonitas: quando uma resposta sai com erro (404, por exemplo) e sem corpo,
// o ASP.NET "reexecuta" a requisição em /erro/404, que mostra a tela de GAME OVER.
app.UseStatusCodePagesWithReExecute("/erro/{0}");

// Cultura fixa em português do Brasil: preços aparecem como "R$ 99,90" e o
// servidor entende a vírgula decimal digitada nos formulários, em qualquer máquina.
var culturaBrasil = new CultureInfo("pt-BR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaBrasil),
    SupportedCultures = new[] { culturaBrasil },
    SupportedUICultures = new[] { culturaBrasil }
});

app.UseRouting();

// Autenticação ANTES de autorização: primeiro descobre QUEM é o usuário,
// depois verifica O QUE ele pode acessar.
app.UseAuthentication();
app.UseAuthorization();

// Rota das "áreas": /Admin/Produtos/Editar/5 cai nos controllers da pasta Areas/Admin.
// Precisa vir ANTES da rota padrão. Sem controller na URL (/Admin), abre o Painel.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Painel}/{action=Index}/{id?}");

// Rota padrão do MVC: /Controller/Action/Id  (ex.: /Home/Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// As telas do Identity são Razor Pages (ex.: /Identity/Account/Login), então precisam disto.
app.MapRazorPages();

app.Run();
