using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Uma linha do pedido: "2 unidades do produto X a R$ 99,90 cada".
    public class ItemPedido
    {
        public int Id { get; set; }

        [Range(1, 999)]
        public int Quantidade { get; set; }

        // Preço "congelado" no momento da compra. Se o preço do produto mudar
        // amanhã, o pedido de hoje continua com o valor que o cliente realmente pagou.
        public decimal PrecoUnitario { get; set; }

        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }

        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }
    }
}
