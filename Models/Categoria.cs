using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Tipo de produto: Jogo, Console, Acessório ou Colecionável.
    // Ficou como tabela (e não enum) para o admin poder criar novas categorias no futuro.
    public class Categoria
    {
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string Nome { get; set; } = string.Empty;

        // Uma categoria tem vários produtos (1 para N).
        public List<Produto> Produtos { get; set; } = new();
    }
}
