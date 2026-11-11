using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Foto de um produto.
    // IMPORTANTE: o arquivo da imagem NÃO fica no banco. Ele é salvo em
    // wwwroot/img/produtos e aqui guardamos só o caminho (ex.: "/img/produtos/sonic2.jpg").
    // Isso deixa o banco leve e permite que o navegador baixe a imagem direto.
    public class ImagemProduto
    {
        public int Id { get; set; }

        [Required, StringLength(260)]
        public string Caminho { get; set; } = string.Empty;

        // Marca a foto que aparece primeiro (capa do produto na vitrine).
        public bool Principal { get; set; }

        // A qual produto esta imagem pertence.
        public int ProdutoId { get; set; }
        public Produto? Produto { get; set; }
    }
}
