using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Item à venda na loja (um jogo, um console, um controle, um boneco...).
    public class Produto
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        // O "?" indica que pode ser nulo, ou seja, a descrição é opcional.
        [StringLength(2000)]
        public string? Descricao { get; set; }

        // decimal é o tipo certo para dinheiro (não tem erros de arredondamento como double).
        // Como o SQLite não tem decimal, o AppDbContext converte para double ao salvar.
        [Range(0, 999999)]
        public decimal Preco { get; set; }

        // Quantidade disponível para venda.
        [Range(0, int.MaxValue)]
        public int Estoque { get; set; }

        // Estado do produto: "Novo", "Usado" ou "Lacrado".
        [Required, StringLength(20)]
        public string Condicao { get; set; } = "Usado";

        // Raridade, no estilo dos jogos: Comum, Raro, Épico ou Lendário.
        // Muda a cor da borda e o selo do produto na vitrine.
        [Required, StringLength(20)]
        public string Raridade { get; set; } = "Comum";

        // Produto inativo não aparece na loja, mas continua no banco
        // (útil para não quebrar pedidos antigos que apontam para ele).
        public bool Ativo { get; set; } = true;

        // Data de cadastro; já recebe "agora" quando o objeto é criado.
        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Chave estrangeira (FK) + propriedade de navegação para a Plataforma.
        // O EF entende a ligação pelo padrão de nome: "Plataforma" + "Id".
        public int PlataformaId { get; set; }
        public Plataforma? Plataforma { get; set; }

        // Mesma ideia para a Categoria.
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        // Um produto pode ter várias fotos.
        public List<ImagemProduto> Imagens { get; set; } = new();

        // Atalho para a foto de capa: a marcada como Principal ou, se não houver, a primeira.
        // Como só tem "get" (não tem "set"), o EF não cria coluna no banco para ela.
        // Só funciona se as Imagens foram carregadas na consulta (com .Include).
        public string? FotoPrincipal =>
            Imagens.OrderByDescending(i => i.Principal).FirstOrDefault()?.Caminho;
    }
}
