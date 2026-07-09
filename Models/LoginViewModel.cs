using System.ComponentModel.DataAnnotations;

namespace LoginApp.Models
{
    public class LoginViewModel
    {
        // DNI o CE (seleccionado con el switch de la vista)
        public string TipoDocumento { get; set; } = "DNI";

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }
    }
}
