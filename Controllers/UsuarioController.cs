using LoginApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LoginApp.Controllers
{
    // Controlador minimo que expone la pantalla "Perfil de usuario".
    // Sirve como pagina protegida donde se demuestra el control de inactividad (20 min).
    public class UsuarioController : Controller
    {
        private readonly string _connectionString;

        public UsuarioController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult Perfil()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
            {
                // No hay sesion activa -> redirige al login como "expirada"
                return RedirectToAction("Index", "Login", new { expirada = true });
            }

            Usuario usuario = ObtenerUsuarioCompleto(usuarioId.Value);
            if (usuario == null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Index", "Login", new { expirada = true });
            }

            ViewBag.NombreSesion = HttpContext.Session.GetString("NombreCompleto");
            ViewBag.CargoSesion = HttpContext.Session.GetString("Cargo");

            return View(usuario);
        }

        [HttpPost]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }

        private Usuario ObtenerUsuarioCompleto(int id)
        {
            const string query = @"SELECT * FROM Usuarios WHERE Id = @Id";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return null;

            return new Usuario
            {
                Id = id,
                Nombres = reader["Nombres"].ToString(),
                PrimerApellido = reader["PrimerApellido"].ToString(),
                SegundoApellido = reader["SegundoApellido"] as string,
                TipoDocumento = reader["TipoDocumento"].ToString(),
                NumeroDocumento = reader["NumeroDocumento"].ToString(),
                FechaNacimiento = reader["FechaNacimiento"] as System.DateTime?,
                Nacionalidad = reader["Nacionalidad"] as string,
                Sexo = reader["Sexo"] as string,
                CorreoPrincipal = reader["CorreoPrincipal"].ToString(),
                CorreoSecundario = reader["CorreoSecundario"] as string,
                TelefonoMovil = reader["TelefonoMovil"] as string,
                TelefonoSecundario = reader["TelefonoSecundario"] as string,
                Cargo = reader["Cargo"] as string,
                Entidad = reader["Entidad"] as string,
                TipoContratacion = reader["TipoContratacion"] as string,
                FechaContratacion = reader["FechaContratacion"] as System.DateTime?,
                Estado = reader["Estado"].ToString()
            };
        }
    }
}
