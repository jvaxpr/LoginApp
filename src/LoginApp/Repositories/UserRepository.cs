using System;
using System.Data;
using LoginApp.Models;
using Microsoft.Data.SqlClient;

namespace LoginApp.Repositories
{
    /// <summary>
    /// The only class in the project that knows about the underlying SQL
    /// Server schema, which still uses Spanish column names (TipoDocumento,
    /// NombreUsuario, etc.) — changing the database schema was intentionally
    /// left out of this refactor to avoid a migration on an already-graded
    /// project. Everywhere else in the codebase (models, services,
    /// controllers, views) works exclusively with the English-named
    /// ApplicationUser properties.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public ApplicationUser? GetByUsername(string username)
        {
            const string query = "SELECT * FROM Usuarios WHERE NombreUsuario = @Username";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Username", username);

            connection.Open();
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        }

        public ApplicationUser? GetById(int id)
        {
            const string query = "SELECT * FROM Usuarios WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            connection.Open();
            using var reader = command.ExecuteReader();
            return reader.Read() ? MapUser(reader) : null;
        }

        public int IncrementFailedAttempts(int userId)
        {
            const string query = @"UPDATE Usuarios SET IntentosLogueo = IntentosLogueo + 1
                                   OUTPUT INSERTED.IntentosLogueo
                                   WHERE Id = @Id";
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", userId);
            connection.Open();
            return (int)command.ExecuteScalar();
        }

        public void ResetFailedAttempts(int userId) =>
            Execute("UPDATE Usuarios SET IntentosLogueo = 0 WHERE Id = @Id", userId);

        public void LockAccount(int userId) =>
            Execute("UPDATE Usuarios SET EstaBloqueado = 1, FechaBloqueo = GETDATE() WHERE Id = @Id", userId);

        public void UnlockAccount(int userId) =>
            Execute(@"UPDATE Usuarios
                       SET EstaBloqueado = 0, FechaBloqueo = NULL, IntentosLogueo = 0
                       WHERE Id = @Id", userId);

        public void ActivateAccount(int userId) =>
            Execute("UPDATE Usuarios SET CuentaActivada = 1, Estado = 'Activo' WHERE Id = @Id", userId);

        private void Execute(string query, int userId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", userId);
            connection.Open();
            command.ExecuteNonQuery();
        }

        // Translates the Spanish database columns into the English
        // properties of the domain model. This used to be duplicated
        // (with slightly different column subsets) in both LoginController
        // and UsuarioController — now it lives in exactly one place.
        private static ApplicationUser MapUser(IDataRecord record)
        {
            return new ApplicationUser
            {
                Id = record.GetInt32(record.GetOrdinal("Id")),
                DocumentType = record["TipoDocumento"].ToString()!,
                DocumentNumber = record["NumeroDocumento"].ToString()!,
                Username = record["NombreUsuario"].ToString()!,
                PasswordHash = record["PasswordHash"].ToString()!,
                FirstName = record["Nombres"].ToString()!,
                PaternalSurname = record["PrimerApellido"].ToString()!,
                MaternalSurname = record["SegundoApellido"] as string,
                BirthDate = record["FechaNacimiento"] as DateTime?,
                Nationality = record["Nacionalidad"] as string,
                Gender = record["Sexo"] as string,
                PrimaryEmail = record["CorreoPrincipal"].ToString()!,
                SecondaryEmail = record["CorreoSecundario"] as string,
                MobilePhone = record["TelefonoMovil"] as string,
                SecondaryPhone = record["TelefonoSecundario"] as string,
                JobTitle = record["Cargo"] as string,
                Organization = record["Entidad"] as string,
                ContractType = record["TipoContratacion"] as string,
                HireDate = record["FechaContratacion"] as DateTime?,
                Status = record["Estado"].ToString()!,
                IsAccountActivated = (bool)record["CuentaActivada"],
                FailedLoginAttempts = (int)record["IntentosLogueo"],
                IsLocked = (bool)record["EstaBloqueado"],
                LockedAt = record["FechaBloqueo"] as DateTime?
            };
        }
    }
}
