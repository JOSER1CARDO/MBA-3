using System.ComponentModel.DataAnnotations;

namespace Tech.Api.ViewModels.Authentication
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = " nome é obrigatório")]
        [StringLength(maximumLength: 50, ErrorMessage = "nome {0} precisa ter entre {2} e {1} caracteres", MinimumLength = 3)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Atributo email é obrigatório")]
        [EmailAddress(ErrorMessage = "Atributo email está em formato inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = " senha é obrigatório")]
        [StringLength(maximumLength: 25, ErrorMessage = " senha precisa ter entre {2} e {1} caracteres", MinimumLength = 8)]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "As senhas não conferem.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Data de nascimento é obrigatório")]
        public DateTime DataNascimento { get; set; }

        public bool Adm { get; set; }
    }
}
