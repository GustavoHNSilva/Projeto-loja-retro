using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace LojaRetro.Models
{
    // Usuário do sistema (cliente ou administrador).
    // Herda de IdentityUser, que já traz Id, UserName, Email, PasswordHash (senha criptografada),
    // PhoneNumber etc. Aqui só acrescentamos o que é específico da nossa loja.
    public class Usuario : IdentityUser
    {
        [StringLength(120)]
        public string NomeCompleto { get; set; } = string.Empty;

        // Um usuário pode ter vários endereços cadastrados.
        public List<Endereco> Enderecos { get; set; } = new();

        // Histórico de compras do usuário.
        public List<Pedido> Pedidos { get; set; } = new();
    }
}
