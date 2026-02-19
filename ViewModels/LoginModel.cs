using System.ComponentModel.DataAnnotations;

namespace AlunosApiOAuth.ViewModels
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Email é  abrigatório")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigátoria")]
        [StringLength(20, ErrorMessage = " A {0} deve ter no mínimo {2} é no máximo {1} carateres.", MinimumLength = 10)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
