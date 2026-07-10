using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginApp.Models
{
    /// <summary>
    /// Domain model for a system user. Property names are in English,
    /// following standard C# naming conventions, even though the underlying
    /// database table (Usuarios) still uses Spanish column names. See
    /// Repositories/UserRepository.cs for the explicit mapping between the
    /// two — that is the only place in the codebase that needs to know
    /// about the Spanish schema.
    /// </summary>
    [Table("Usuarios")]
    public class ApplicationUser
    {
        public int Id { get; set; }

        // ---- Access data ----
        [Required, MaxLength(10)]
        public string DocumentType { get; set; } = string.Empty; // "DNI" or "CE"

        [Required, MaxLength(20)]
        public string DocumentNumber { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        // ---- Personal data ("Perfil de usuario" screen) ----
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string PaternalSurname { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? MaternalSurname { get; set; }

        public DateTime? BirthDate { get; set; }

        [MaxLength(50)]
        public string? Nationality { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [Required, MaxLength(150)]
        public string PrimaryEmail { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? SecondaryEmail { get; set; }

        [MaxLength(20)]
        public string? MobilePhone { get; set; }

        [MaxLength(20)]
        public string? SecondaryPhone { get; set; }

        [MaxLength(100)]
        public string? JobTitle { get; set; }

        [MaxLength(150)]
        public string? Organization { get; set; }

        [MaxLength(50)]
        public string? ContractType { get; set; }

        public DateTime? HireDate { get; set; }

        // ---- Status / activation ----
        [Required, MaxLength(20)]
        public string Status { get; set; } = "Activo";

        public bool IsAccountActivated { get; set; }

        // ---- Login attempt & lockout control (business rules) ----
        public int FailedLoginAttempts { get; set; } // CVF: Contador de Validaciones Fallidas

        public bool IsLocked { get; set; }

        public DateTime? LockedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
