using System.ComponentModel.DataAnnotations;

namespace LojaRetro.Models
{
    // Endereço de entrega de um usuário.
    public class Endereco
    {
        public int Id { get; set; }

        // CEP guardado como texto: tem zero à esquerda e hífen, não é número para fazer contas.
        [Required, StringLength(9)]
        public string Cep { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Rua { get; set; } = string.Empty;

        // Texto também, porque existem números como "123A" ou "S/N".
        [Required, StringLength(10)]
        public string Numero { get; set; } = string.Empty;

        // Opcional (apartamento, bloco...).
        [StringLength(80)]
        public string? Complemento { get; set; }

        [Required, StringLength(80)]
        public string Cidade { get; set; } = string.Empty;

        // Sigla do estado: SP, RJ, MG...
        [Required, StringLength(2)]
        public string Estado { get; set; } = string.Empty;

        // FK para o usuário. É string porque o Id do IdentityUser é um texto (GUID).
        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public Usuario? Usuario { get; set; }
    }
}
