using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Carrinho de compras. Cada usuário tem no máximo um carrinho
    // (o AppDbContext cria um índice único em UsuarioId para garantir isso).
    // Guardar o carrinho no banco faz ele "sobreviver" se o usuário trocar de dispositivo.
    public class Carrinho
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }

        public List<ItemCarrinho> ItensCarrinho { get; set; } = new();
    }
}
