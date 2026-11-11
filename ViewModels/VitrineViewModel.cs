using LojaRetro.Models;

namespace LojaRetro.ViewModels
{
    // "ViewModel" é uma classe feita sob medida para UMA tela: junta tudo o que a view
    // precisa mostrar. Não vira tabela no banco (não está no AppDbContext).
    // Esta é a da vitrine: os produtos encontrados + as opções e valores dos filtros.
    public class VitrineViewModel
    {
        public List<Produto> Produtos { get; set; } = new();

        // Opções dos filtros.
        public List<Plataforma> Plataformas { get; set; } = new();
        public List<Categoria> Categorias { get; set; } = new();

        // O que o visitante escolheu (para manter os filtros preenchidos na tela).
        public string? Busca { get; set; }
        public int? PlataformaId { get; set; }
        public int? CategoriaId { get; set; }

        public bool TemFiltro =>
            !string.IsNullOrWhiteSpace(Busca) || PlataformaId != null || CategoriaId != null;
    }
}
