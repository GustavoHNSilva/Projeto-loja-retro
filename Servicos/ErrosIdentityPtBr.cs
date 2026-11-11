using Microsoft.AspNetCore.Identity;

namespace LojaRetro.Servicos
{
    // O Identity gera as suas mensagens de erro (senha fraca, e-mail repetido...) em inglês,
    // por meio da classe IdentityErrorDescriber. Aqui herdamos dela e trocamos os textos.
    // "override" = substitui o método original. O "Code" fica igual; só a "Description" muda.
    // Esta classe é ligada no Program.cs com .AddErrorDescriber<ErrosIdentityPtBr>().
    public class ErrosIdentityPtBr : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            new() { Code = nameof(DefaultError), Description = "Ocorreu um erro inesperado. Tente de novo." };

        // ----- Senha -----
        public override IdentityError PasswordTooShort(int length) =>
            new() { Code = nameof(PasswordTooShort), Description = $"A senha deve ter pelo menos {length} caracteres." };

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "A senha deve ter pelo menos um símbolo (ex.: @, #, !)." };

        public override IdentityError PasswordRequiresDigit() =>
            new() { Code = nameof(PasswordRequiresDigit), Description = "A senha deve ter pelo menos um número (0-9)." };

        public override IdentityError PasswordRequiresLower() =>
            new() { Code = nameof(PasswordRequiresLower), Description = "A senha deve ter pelo menos uma letra minúscula (a-z)." };

        public override IdentityError PasswordRequiresUpper() =>
            new() { Code = nameof(PasswordRequiresUpper), Description = "A senha deve ter pelo menos uma letra maiúscula (A-Z)." };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"A senha deve ter pelo menos {uniqueChars} caracteres diferentes." };

        public override IdentityError PasswordMismatch() =>
            new() { Code = nameof(PasswordMismatch), Description = "Senha incorreta." };

        public override IdentityError UserAlreadyHasPassword() =>
            new() { Code = nameof(UserAlreadyHasPassword), Description = "Este usuário já tem uma senha definida." };

        // ----- E-mail e nome de usuário -----
        // No nosso site o nome de usuário É o e-mail, por isso as duas mensagens falam de e-mail.
        public override IdentityError DuplicateUserName(string userName) =>
            new() { Code = nameof(DuplicateUserName), Description = $"Já existe uma conta com o e-mail '{userName}'." };

        public override IdentityError DuplicateEmail(string email) =>
            new() { Code = nameof(DuplicateEmail), Description = $"Já existe uma conta com o e-mail '{email}'." };

        public override IdentityError InvalidUserName(string? userName) =>
            new() { Code = nameof(InvalidUserName), Description = $"O e-mail '{userName}' é inválido." };

        public override IdentityError InvalidEmail(string? email) =>
            new() { Code = nameof(InvalidEmail), Description = $"O e-mail '{email}' é inválido." };

        // ----- Perfis (roles) -----
        public override IdentityError DuplicateRoleName(string role) =>
            new() { Code = nameof(DuplicateRoleName), Description = $"O perfil '{role}' já existe." };

        public override IdentityError InvalidRoleName(string? role) =>
            new() { Code = nameof(InvalidRoleName), Description = $"O nome de perfil '{role}' é inválido." };

        public override IdentityError UserAlreadyInRole(string role) =>
            new() { Code = nameof(UserAlreadyInRole), Description = $"O usuário já tem o perfil '{role}'." };

        public override IdentityError UserNotInRole(string role) =>
            new() { Code = nameof(UserNotInRole), Description = $"O usuário não tem o perfil '{role}'." };

        // ----- Outros -----
        public override IdentityError InvalidToken() =>
            new() { Code = nameof(InvalidToken), Description = "Código inválido ou vencido." };

        public override IdentityError ConcurrencyFailure() =>
            new() { Code = nameof(ConcurrencyFailure), Description = "Os dados foram alterados por outra pessoa. Recarregue a página e tente de novo." };

        public override IdentityError UserLockoutNotEnabled() =>
            new() { Code = nameof(UserLockoutNotEnabled), Description = "O bloqueio de conta não está ativado para este usuário." };
    }
}
