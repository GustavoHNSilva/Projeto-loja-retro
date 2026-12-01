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

            // ----- 5. Produtos de demonstração -----
            // Só entram quando a tabela de produtos está vazia (banco recém-criado), para quem
            // baixar o projeto já ver a vitrine cheia. Atenção: se o admin apagar TODOS os
            // produtos, estes voltam no próximo início do site.
            if (!await context.Produtos.AnyAsync())
            {
                // Busca os Ids pelo nome (os números podem variar de um banco para outro).
                var plat = await context.Plataformas.ToDictionaryAsync(p => p.Nome, p => p.Id);
                var cat = await context.Categorias.ToDictionaryAsync(c => c.Nome, c => c.Id);

                // (nome, descrição, preço, estoque, condição, plataforma, categoria)
                var demo = new (string Nome, string Descricao, decimal Preco, int Estoque, string Condicao, string Plataforma, string Categoria)[]
                {
                    ("Sonic The Hedgehog 2", "Clássico de plataforma da Sega, com Tails e as fases de bônus. Cartucho testado.", 129.90m, 4, "Usado", "Mega Drive", "Jogo"),
                    ("Streets of Rage 2", "O melhor beat 'em up da geração. Cartucho original com caixa.", 189.90m, 2, "Usado", "Mega Drive", "Jogo"),
                    ("Super Mario World", "Mario e Yoshi na aventura que acompanhou o lançamento do console.", 249.90m, 3, "Usado", "Super Nintendo", "Jogo"),
                    ("Donkey Kong Country", "Gráficos pré-renderizados que impressionaram em 1994.", 199.90m, 1, "Lacrado", "Super Nintendo", "Jogo"),
                    ("Console Mega Drive III", "Console compacto com fonte e cabo AV. Revisado e funcionando.", 599.90m, 2, "Usado", "Mega Drive", "Console"),
                    ("Console Super Nintendo", "Versão americana com 1 controle. Limpo e testado.", 799.00m, 1, "Usado", "Super Nintendo", "Console"),
                    ("Console Master System II", "Versão compacta do 8 bits da Sega, com 2 controles e cabo AV.", 449.90m, 1, "Usado", "Master System", "Console"),
                    ("Console PlayStation (PSone)", "Modelo pequeno do PlayStation 1, com fonte e 1 controle.", 399.90m, 2, "Usado", "PlayStation", "Console"),
                    ("Console Nintendo 64", "Cor cinza clássica, com 1 controle e Expansion Pak. Testado.", 549.90m, 1, "Usado", "Nintendo 64", "Console"),
                    ("Game Boy Classic", "O portátil original, tela limpa, sem riscos. Pilhas não inclusas.", 329.90m, 2, "Usado", "Game Boy", "Console"),
                    ("Golden Axe", "Beat 'em up com machado, magia e muita nostalgia. Cartucho testado.", 119.90m, 3, "Usado", "Mega Drive", "Jogo"),
                    ("Crash Bandicoot", "Aventura de plataforma em 3D do PlayStation. Disco sem riscos.", 139.90m, 2, "Usado", "PlayStation", "Jogo"),
                    ("Controle Super Nintendo", "Controle de 6 botões, original, em ótimo estado.", 149.90m, 5, "Usado", "Super Nintendo", "Acessório"),
                    ("Memory Card PlayStation", "Cartão de memória de 15 blocos para o PlayStation 1.", 59.90m, 8, "Novo", "PlayStation", "Acessório"),
                    ("Revista Ação Games nº 1", "Edição de colecionador, com pôster. Pequenos sinais de uso.", 89.90m, 1, "Usado", "Master System", "Colecionável"),
                    ("Boneco Sonic 15 cm", "Figura de vinil do Sonic, na caixa original.", 79.90m, 0, "Lacrado", "Mega Drive", "Colecionável"),
                };

                // Raridade de alguns produtos (os que não estão aqui ficam "Comum").
                var raridades = new Dictionary<string, string>
                {
                    ["Streets of Rage 2"] = "Raro",
                    ["Super Mario World"] = "Raro",
                    ["Console Nintendo 64"] = "Raro",
                    ["Console Mega Drive III"] = "Raro",
                    ["Donkey Kong Country"] = "Épico",
                    ["Console Super Nintendo"] = "Épico",
                    ["Revista Ação Games nº 1"] = "Lendário",
                };

                foreach (var d in demo)
                {
                    context.Produtos.Add(new Produto
                    {
                        Nome = d.Nome,
                        Descricao = d.Descricao,
                        Preco = d.Preco,
                        Estoque = d.Estoque,
                        Condicao = d.Condicao,
                        Raridade = raridades.GetValueOrDefault(d.Nome, "Comum"),
                        PlataformaId = plat[d.Plataforma],
                        CategoriaId = cat[d.Categoria]
                    });
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
