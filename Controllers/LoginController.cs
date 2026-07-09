using System;
using System.Data;
using LoginApp.Helpers;
using LoginApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LoginApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly string _connectionString;

        // ---------------------------------------------------------
        // Reglas de negocio (según diagrama de flujo del Figma)
        // ---------------------------------------------------------
        private const int MAX_INTENTOS_FALLIDOS = 5;   // al llegar aquí -> cuenta bloqueada
        private const int MINUTOS_BLOQUEO = 15;         // duración del bloqueo temporal
        public const int MINUTOS_INACTIVIDAD = 20;      // debe coincidir con Session.IdleTimeout en Program.cs

        public LoginController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: /Login
        [HttpGet]
        public IActionResult Index(bool expirada = false)
        {
            // Si ya existe una sesión activa, se va directo al perfil
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
                return RedirectToAction("Perfil", "Usuario");

            if (expirada)
            {
                ViewBag.SesionExpirada =
                    "Su sesión ha expirado debido a inactividad. Por favor, inicie sesión nuevamente.";
            }

            return View(new LoginViewModel());
        }

        // POST: /Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Usuario usuario = ObtenerUsuarioPorNombreUsuario(model.NombreUsuario);

            if (usuario == null)
            {
                ViewBag.ErrorUsuario = "Usuario incorrecto";
                return View(model);
            }

            // 1) ¿La cuenta ya está bloqueada?
            if (usuario.EstaBloqueado)
            {
                bool bloqueoVigente = usuario.FechaBloqueo.HasValue &&
                    DateTime.Now < usuario.FechaBloqueo.Value.AddMinutes(MINUTOS_BLOQUEO);

                if (bloqueoVigente)
                {
                    return RedirectToAction("CuentaBloqueada");
                }

                // Ya pasaron los MINUTOS_BLOQUEO: se libera automáticamente antes de continuar
                LiberarBloqueo(usuario.Id);
                usuario.EstaBloqueado = false;
                usuario.IntentosLogueo = 0;
            }

            // 2) ¿Las credenciales son válidas?
            bool credencialesValidas = PasswordHelper.VerifyPassword(model.Password, usuario.PasswordHash);

            if (credencialesValidas)
            {
                ReiniciarIntentos(usuario.Id);

                HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                HttpContext.Session.SetString("NombreCompleto",
                    $"{usuario.PrimerApellido} {usuario.SegundoApellido}, {usuario.Nombres}");
                HttpContext.Session.SetString("Cargo", usuario.Cargo ?? string.Empty);

                return RedirectToAction("Perfil", "Usuario");
            }

            // 3) Credenciales inválidas -> incrementar CVF (Contador de Validaciones Fallidas)
            int intentos = IncrementarIntentos(usuario.Id);

            if (intentos >= MAX_INTENTOS_FALLIDOS)
            {
                BloquearUsuario(usuario.Id);
                // TODO (regla N2 del flujo): enviar correo notificando el bloqueo temporal de la cuenta
                return RedirectToAction("CuentaBloqueada");
            }

            if (intentos == 3 || intentos == 4)
            {
                // Alerta de advertencia (intentos 3 y 4, según el flujo)
                ViewBag.Advertencia =
                    $"Contraseña incorrecta. Le queda(n) {MAX_INTENTOS_FALLIDOS - intentos} intento(s) " +
                    "antes de que su cuenta sea bloqueada.";
            }
            else
            {
                ViewBag.ErrorPassword = "Contraseña incorrecta";
            }

            return View(model);
        }

        // GET: /Login/CuentaBloqueada
        [HttpGet]
        public IActionResult CuentaBloqueada()
        {
            return View();
        }

        // GET: /Login/ActivarCuenta/5
        // Flujo inicial de un usuario nuevo (primer paso del diagrama)
        [HttpGet]
        public IActionResult ActivarCuenta(int id)
        {
            Usuario usuario = ObtenerUsuarioPorId(id);
            if (usuario == null) return NotFound();

            if (!usuario.CuentaActivada)
                ActivarCuentaEnBD(id);

            ViewBag.NombrePila = usuario.Nombres.Split(' ')[0];
            return View();
        }

        // POST: /Login/ExtenderSesion  (AJAX - botón "Extender sesión" del modal)
        [HttpPost]
        public IActionResult ExtenderSesion()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return Json(new { activa = false });

            // Cualquier escritura en Session reinicia el IdleTimeout deslizante del servidor
            HttpContext.Session.SetString("UltimaActividad", DateTime.Now.ToString("o"));
            return Json(new { activa = true });
        }

        // GET: /Login/VerificarSesion (AJAX - ping opcional de estado)
        [HttpGet]
        public IActionResult VerificarSesion()
        {
            bool activa = HttpContext.Session.GetInt32("UsuarioId") != null;
            return Json(new { activa });
        }

        // POST: /Login/CerrarSesion
        [HttpPost]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", new { expirada = true });
        }

        // =========================================================
        // Acceso a datos (ADO.NET / Microsoft.Data.SqlClient)
        // =========================================================

        private Usuario ObtenerUsuarioPorNombreUsuario(string nombreUsuario)
        {
            const string query = @"SELECT Id, TipoDocumento, NumeroDocumento, NombreUsuario, PasswordHash,
                                          Nombres, PrimerApellido, SegundoApellido, Cargo, Entidad,
                                          Estado, CuentaActivada, IntentosLogueo, EstaBloqueado, FechaBloqueo
                                   FROM Usuarios WHERE NombreUsuario = @NombreUsuario";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        private Usuario ObtenerUsuarioPorId(int id)
        {
            const string query = @"SELECT Id, TipoDocumento, NumeroDocumento, NombreUsuario, PasswordHash,
                                          Nombres, PrimerApellido, SegundoApellido, Cargo, Entidad,
                                          Estado, CuentaActivada, IntentosLogueo, EstaBloqueado, FechaBloqueo
                                   FROM Usuarios WHERE Id = @Id";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapearUsuario(reader) : null;
        }

        private static Usuario MapearUsuario(IDataReader reader)
        {
            return new Usuario
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                TipoDocumento = reader["TipoDocumento"].ToString(),
                NumeroDocumento = reader["NumeroDocumento"].ToString(),
                NombreUsuario = reader["NombreUsuario"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                Nombres = reader["Nombres"].ToString(),
                PrimerApellido = reader["PrimerApellido"].ToString(),
                SegundoApellido = reader["SegundoApellido"] as string,
                Cargo = reader["Cargo"] as string,
                Entidad = reader["Entidad"] as string,
                Estado = reader["Estado"].ToString(),
                CuentaActivada = (bool)reader["CuentaActivada"],
                IntentosLogueo = (int)reader["IntentosLogueo"],
                EstaBloqueado = (bool)reader["EstaBloqueado"],
                FechaBloqueo = reader["FechaBloqueo"] as DateTime?
            };
        }

        private int IncrementarIntentos(int usuarioId)
        {
            const string query = @"UPDATE Usuarios SET IntentosLogueo = IntentosLogueo + 1
                                   OUTPUT INSERTED.IntentosLogueo
                                   WHERE Id = @Id";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", usuarioId);
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        private void ReiniciarIntentos(int usuarioId)
        {
            EjecutarNonQuery("UPDATE Usuarios SET IntentosLogueo = 0 WHERE Id = @Id", usuarioId);
        }

        private void BloquearUsuario(int usuarioId)
        {
            const string query = @"UPDATE Usuarios
                                   SET EstaBloqueado = 1, FechaBloqueo = GETDATE()
                                   WHERE Id = @Id";
            EjecutarNonQuery(query, usuarioId);
        }

        private void LiberarBloqueo(int usuarioId)
        {
            const string query = @"UPDATE Usuarios
                                   SET EstaBloqueado = 0, FechaBloqueo = NULL, IntentosLogueo = 0
                                   WHERE Id = @Id";
            EjecutarNonQuery(query, usuarioId);
        }

        private void ActivarCuentaEnBD(int usuarioId)
        {
            EjecutarNonQuery("UPDATE Usuarios SET CuentaActivada = 1, Estado = 'Activo' WHERE Id = @Id", usuarioId);
        }

        private void EjecutarNonQuery(string query, int usuarioId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", usuarioId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
