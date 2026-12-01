using System.ComponentModel.DataAnnotations;
using LojaRetro.Models;

namespace LojaRetro.ViewModels
{
    // Tela de finalizar a compra: resumo do carrinho + escolha do endereço de entrega.
    public class FinalizarPedidoViewModel
    {
        // ----- Só para exibir (preenchido pelo controller) -----
        public List<ItemCarrinho> Itens { get; set; } = new();
        public List<Endereco> Enderecos { get; set; } = new();
        // Soma dos itens, antes do cupom.
        public decimal Subtotal => Itens.Sum(i => i.Quantidade * (i.Produto?.Preco ?? 0));

        // Cupom aplicado automaticamente pelo controller (ex.: "VIDA EXTRA" na primeira compra).
        public string? Cupom { get; set; }
        public decimal Desconto { get; set; }

        // O que o cliente paga: subtotal menos o desconto.
        public decimal Total => Subtotal - Desconto;

        // ----- O que o formulário envia -----
        // Id de um endereço já salvo. Vazio (null) = a pessoa vai digitar um endereço novo.
        public int? EnderecoId { get; set; }

        // Campos do endereço novo. Não usam [Required] porque só são obrigatórios
        // quando EnderecoId está vazio; essa regra é conferida no PedidosController.
        [Display(Name = "CEP")]
        [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Digite o CEP no formato 00000-000.")]
        public string? Cep { get; set; }

        [Display(Name = "Rua")]
        [StringLength(150, ErrorMessage = "A rua pode ter no máximo {1} caracteres.")]
        public string? Rua { get; set; }

        [Display(Name = "Número")]
        [StringLength(10, ErrorMessage = "O número pode ter no máximo {1} caracteres.")]
        public string? Numero { get; set; }

        [Display(Name = "Complemento (opcional)")]
        [StringLength(80, ErrorMessage = "O complemento pode ter no máximo {1} caracteres.")]
        public string? Complemento { get; set; }

        [Display(Name = "Cidade")]
        [StringLength(80, ErrorMessage = "A cidade pode ter no máximo {1} caracteres.")]
        public string? Cidade { get; set; }

        [Display(Name = "Estado (UF)")]
        [RegularExpression(@"^[A-Za-z]{2}$", ErrorMessage = "Use a sigla do estado, com 2 letras (ex.: SP).")]
        public string? Estado { get; set; }
    }
}
