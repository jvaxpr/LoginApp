using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginApp.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        // ---- Datos de acceso ----
        [Required, MaxLength(10)]
        public string TipoDocumento { get; set; } // "DNI" o "CE"

        [Required, MaxLength(20)]
        public string NumeroDocumento { get; set; }

        [Required, MaxLength(50)]
        public string NombreUsuario { get; set; }

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; }

        // ---- Datos personales (pantalla "Perfil de usuario") ----
        [Required, MaxLength(100)]
        public string Nombres { get; set; }

        [Required, MaxLength(100)]
        public string PrimerApellido { get; set; }

        [MaxLength(100)]
        public string SegundoApellido { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [MaxLength(50)]
        public string Nacionalidad { get; set; }

        [MaxLength(20)]
        public string Sexo { get; set; }

        [Required, MaxLength(150)]
        public string CorreoPrincipal { get; set; }

        [MaxLength(150)]
        public string CorreoSecundario { get; set; }

        [MaxLength(20)]
        public string TelefonoMovil { get; set; }

        [MaxLength(20)]
        public string TelefonoSecundario { get; set; }

        [MaxLength(100)]
        public string Cargo { get; set; }

        [MaxLength(150)]
        public string Entidad { get; set; }

        [MaxLength(50)]
        public string TipoContratacion { get; set; }

        public DateTime? FechaContratacion { get; set; }

        // ---- Estado / activación ----
        [Required, MaxLength(20)]
        public string Estado { get; set; } = "Activo";

        public bool CuentaActivada { get; set; } = false;

        // ---- Control de intentos de login y bloqueo (reglas de negocio) ----
        public int IntentosLogueo { get; set; } = 0; // CVF: Contador de Validaciones Fallidas

        public bool EstaBloqueado { get; set; } = false;

        public DateTime? FechaBloqueo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
