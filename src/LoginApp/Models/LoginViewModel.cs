using System.ComponentModel.DataAnnotations;

namespace LoginApp.Models
{
    public class LoginViewModel
    {
        // DNI or CE (set by the tab switch in the view)
        public string DocumentType { get; set; } = "DNI";

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [Display(Name = "Usuario")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }
}
