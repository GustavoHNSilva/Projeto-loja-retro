using LojaRetro.Models;

namespace LojaRetro.ViewModels
{
    // Tudo o que a página inicial precisa mostrar, reunido numa classe só.
    public class HomeViewModel
    {
        // Os cartões "Selecione a fase" (um por categoria).
        public List<Categoria> Categorias { get; set; } = new();

        // A galeria "Escolha o seu console" (uma por plataforma, com a contagem de produtos).
        public List<PlataformaResumo> Plataformas { get; set; } = new();

        // Vitrines de destaque: os produtos mais recentes de cada tipo.
        public List<Produto> Consoles { get; set; } = new();
        public List<Produto> Jogos { get; set; } = new();

        // Números do "placar" da loja.
        public int TotalProdutos { get; set; }
        public int TotalUnidades { get; set; }
    }

    // Resumo de uma plataforma: nome e quantos produtos ATIVOS ela tem.
    // "record" é uma forma curta de declarar uma classe só de dados.
    public record PlataformaResumo(int Id, string Nome, int Produtos);
}
