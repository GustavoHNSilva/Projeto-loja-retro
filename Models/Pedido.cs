using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Uma compra finalizada.
    public class Pedido
    {
        public int Id { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.Now;

        // Situação do pedido. Exemplos: "Aguardando pagamento", "Pago", "Enviado", "Entregue", "Cancelado".
        [Required, StringLength(40)]
        public string Status { get; set; } = "Aguardando pagamento";

        // Valor total do pedido (soma de Quantidade x PrecoUnitario dos itens).
        public decimal Total { get; set; }

        // Cópia em TEXTO do endereço no momento da compra.
        // Assim, se o cliente editar ou apagar o endereço depois, o pedido antigo
        // continua mostrando para onde foi realmente enviado.
        [Required, StringLength(400)]
        public string EnderecoEntrega { get; set; } = string.Empty;

        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }

        public List<ItemPedido> ItensPedido { get; set; } = new();
    }
}
