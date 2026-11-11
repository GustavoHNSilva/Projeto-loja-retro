using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Representa um videogame/plataforma: Mega Drive, Super Nintendo, etc.
    // O Entity Framework transforma cada classe "Model" em uma tabela no banco.
    public class Plataforma
    {
        // Propriedade chamada "Id" vira automaticamente a chave primária (PK),
        // e o banco gera o número sozinho (autoincremento).
        public int Id { get; set; }

        // [Required] = campo obrigatório (vira NOT NULL no banco).
        // [StringLength] = tamanho máximo do texto.
        [Required, StringLength(60)]
        public string Nome { get; set; } = string.Empty;

        // Propriedade de navegação: uma plataforma tem VÁRIOS produtos (relação 1 para N).
        // Não vira coluna; o EF usa a chave estrangeira PlataformaId lá em Produto.
        public List<Produto> Produtos { get; set; } = new();
    }
}
