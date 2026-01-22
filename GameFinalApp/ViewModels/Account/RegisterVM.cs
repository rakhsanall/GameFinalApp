using System.ComponentModel.DataAnnotations;

namespace GameFinalApp.ViewModels.Account
{
    public class RegisterVM
    {
        [Required,MaxLength(255)]
        public string UserName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; }
        [Required,MinLength(6), DataType(DataType.Password),Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
