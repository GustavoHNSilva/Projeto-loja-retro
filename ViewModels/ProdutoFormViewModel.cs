using System.ComponentModel.DataAnnotations;
using LojaRetro.Models;

namespace LojaRetro.ViewModels
{
    // Formulário de cadastro/edição de produto do painel admin.
    // Usamos um ViewModel em vez do Produto direto por três motivos:
    //   1. mensagens de erro em português;
    //   2. receber os arquivos de imagem enviados (IFormFile), que não existem no Model;
    //   3. o admin só altera os campos que estão aqui (ninguém "injeta" CriadoEm, por exemplo).
    public class ProdutoFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do produto.")]
        [StringLength(120, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "A descrição pode ter no máximo {1} caracteres.")]
        [Display(Name = "Descrição (opcional)")]
        public string? Descricao { get; set; }

        // decimal? (com "?") para o campo começar vazio em vez de "0".
        [Required(ErrorMessage = "Informe o preço.")]
        [Range(0.01, 999999, ErrorMessage = "O preço deve ficar entre {1} e {2}.")]
        [Display(Name = "Preço (R$)")]
        public decimal? Preco { get; set; }

        [Required(ErrorMessage = "Informe o estoque.")]
        [Range(0, 99999, ErrorMessage = "O estoque deve ficar entre {1} e {2}.")]
        [Display(Name = "Estoque")]
        public int? Estoque { get; set; }

        [Required(ErrorMessage = "Escolha a condição.")]
        [Display(Name = "Condição")]
        public string Condicao { get; set; } = "Usado";

        [Required(ErrorMessage = "Escolha a raridade.")]
        [Display(Name = "Raridade")]
        public string Raridade { get; set; } = "Comum";

        [Display(Name = "Ativo (aparece na loja)")]
        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "Escolha a plataforma.")]
        [Display(Name = "Plataforma")]
        public int? PlataformaId { get; set; }

        [Required(ErrorMessage = "Escolha a categoria.")]
        [Display(Name = "Categoria")]
        public int? CategoriaId { get; set; }

        // Arquivos escolhidos no <input type="file" multiple>.
        [Display(Name = "Adicionar fotos")]
        public List<IFormFile> NovasImagens { get; set; } = new();

        // ----- Só para exibir (preenchido pelo controller) -----
        public List<ImagemProduto> Imagens { get; set; } = new();
        public List<Plataforma> Plataformas { get; set; } = new();
        public List<Categoria> Categorias { get; set; } = new();
    }
}
