using System.ComponentModel.DataAnnotations;

namespace HospitalWeb.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Въведете потребителско име")]
        public string UserName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Въведете парола")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
