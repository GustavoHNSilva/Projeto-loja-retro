using LojaRetro.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LojaRetro.Data
{
    // O DbContext é a "ponte" entre o C# e o banco de dados.
    // Herdar de IdentityDbContext<Usuario> já cria as tabelas do Identity
    // (AspNetUsers, AspNetRoles, AspNetUserRoles...) usando a nossa classe Usuario.
    public class AppDbContext : IdentityDbContext<Usuario>
    {
        // As opções (qual banco, connection string) são passadas pelo Program.cs.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Cada DbSet vira uma tabela. É por eles que fazemos consultas,
        // ex.: _context.Produtos.Where(p => p.Ativo).ToList()
        public DbSet<Plataforma> Plataformas => Set<Plataforma>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<ImagemProduto> ImagensProduto => Set<ImagemProduto>();
        public DbSet<Endereco> Enderecos => Set<Endereco>();
        public DbSet<Carrinho> Carrinhos => Set<Carrinho>();
        public DbSet<ItemCarrinho> ItensCarrinho => Set<ItemCarrinho>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

        // Aqui fazemos configurações que não dá (ou não é prático) fazer com atributos nas classes.
        // Isso se chama "Fluent API".
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // OBRIGATÓRIO chamar o base primeiro: é ele que configura as tabelas do Identity.
            base.OnModelCreating(builder);

            // ----- Conversão de decimal -----
            // O SQLite não tem tipo decimal nativo. Sem isso, o EF não conseguiria
            // ordenar/comparar preços direito. Convertendo para double, o valor vira REAL no banco.
            builder.Entity<Produto>().Property(p => p.Preco).HasConversion<double>();
            builder.Entity<Pedido>().Property(p => p.Total).HasConversion<double>();
            builder.Entity<Pedido>().Property(p => p.Desconto).HasConversion<double>();
            builder.Entity<ItemPedido>().Property(i => i.PrecoUnitario).HasConversion<double>();

            // ----- Nomes únicos -----
            // Impede cadastrar duas plataformas/categorias com o mesmo nome.
            builder.Entity<Plataforma>().HasIndex(p => p.Nome).IsUnique();
            builder.Entity<Categoria>().HasIndex(c => c.Nome).IsUnique();

            // ----- Um carrinho por usuário -----
            builder.Entity<Carrinho>().HasIndex(c => c.UsuarioId).IsUnique();

            // ----- Comportamento ao excluir (DeleteBehavior) -----
            // Restrict = o banco NÃO deixa apagar a plataforma/categoria se houver produtos nela.
            builder.Entity<Produto>()
                .HasOne(p => p.Plataforma)
                .WithMany(pl => pl.Produtos)
                .HasForeignKey(p => p.PlataformaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Também não deixa apagar um produto que já foi vendido (preserva o histórico).
            // Para "tirar da loja", o certo é marcar Ativo = false.
            builder.Entity<ItemPedido>()
                .HasOne(i => i.Produto)
                .WithMany()
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade = se apagar o carrinho, apaga os itens dele junto.
            // (Imagens de produto e itens de pedido já são Cascade por padrão no EF.)
            builder.Entity<ItemCarrinho>()
                .HasOne(i => i.Carrinho)
                .WithMany(c => c.ItensCarrinho)
                .HasForeignKey(i => i.CarrinhoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
