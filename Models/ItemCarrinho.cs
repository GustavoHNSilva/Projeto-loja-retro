using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Uma linha do carrinho: "2 unidades do produto X".
    // Repare que NÃO há preço aqui: o carrinho sempre mostra o preço ATUAL do produto.
    // O preço só é "congelado" quando o pedido é fechado (veja ItemPedido).
    public class ItemCarrinho
    {
        public int Id { get; set; }

        [Range(1, 999)]
        public int Quantidade { get; set; }

        public int CarrinhoId { get; set; }
        public Carrinho? Carrinho { get; set; }

        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }
    }
}
