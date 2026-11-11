using LojaRetro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Data
{
    // Seed = "semente": dados iniciais que o sistema precisa para funcionar.
    // Este método roda toda vez que a aplicação inicia, mas só insere o que ainda NÃO existe,
    // então pode rodar várias vezes sem duplicar nada.
    public static class SeedDados
    {
        public const string PerfilAdmin = "Admin";
        public const string PerfilCliente = "Cliente";

        public static async Task InicializarAsync(IServiceProvider services)
        {
            // Pegamos os serviços registrados no Program.cs (injeção de dependência).
            var context = services.GetRequiredService<AppDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<Usuario>>();
            var config = services.GetRequiredService<IConfiguration>();

            // Aplica migrations pendentes (se você esquecer o "dotnet ef database update",
            // o banco é criado/atualizado aqui mesmo ao iniciar).
            await context.Database.MigrateAsync();

            // ----- 1. Perfis (roles) -----
            foreach (var perfil in new[] { PerfilAdmin, PerfilCliente })
            {
                if (!await roleManager.RoleExistsAsync(perfil))
                {
                    await roleManager.CreateAsync(new IdentityRole(perfil));
                }
            }

            // ----- 2. Usuário administrador inicial -----
            // E-mail e senha vêm do appsettings.json (seção "AdminInicial").
            var emailAdmin = config["AdminInicial:Email"] ?? "admin@lojaretro.com";
            var senhaAdmin = config["AdminInicial:Senha"] ?? "Admin@123";

            if (await userManager.FindByEmailAsync(emailAdmin) == null)
            {
                var admin = new Usuario
                {
                    UserName = emailAdmin,      // o Identity usa o UserName para fazer login
                    Email = emailAdmin,
                    NomeCompleto = "Administrador",
                    EmailConfirmed = true       // já confirmado, para poder logar direto
                };

                // CreateAsync grava o usuário com a senha criptografada (hash), nunca em texto puro.
                var resultado = await userManager.CreateAsync(admin, senhaAdmin);
                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, PerfilAdmin);
                }
                else
                {
                    // Se a senha não atender às regras do Identity, avisamos o motivo.
                    var erros = string.Join("; ", resultado.Errors.Select(e => e.Description));
                    throw new Exception($"Não foi possível criar o admin inicial: {erros}");
                }
            }

            // ----- 3. Plataformas de exemplo -----
            var plataformas = new[]
            {
                "Mega Drive", "Super Nintendo", "Master System",
                "Nintendo 64", "PlayStation", "Game Boy"
            };
            foreach (var nome in plataformas)
            {
                // AnyAsync pergunta ao banco "existe alguma com esse nome?"
                if (!await context.Plataformas.AnyAsync(p => p.Nome == nome))
                {
                    context.Plataformas.Add(new Plataforma { Nome = nome });
                }
            }

            // ----- 4. Categorias -----
            var categorias = new[] { "Jogo", "Console", "Acessório", "Colecionável" };
            foreach (var nome in categorias)
            {
                if (!await context.Categorias.AnyAsync(c => c.Nome == nome))
                {
                    context.Categorias.Add(new Categoria { Nome = nome });
                }
            }

            // Até aqui os Add() ficaram só na memória; SaveChangesAsync grava tudo no banco de uma vez.
            await context.SaveChangesAsync();
        }
    }
}
