using System.Text;
using Ghips.Autotriaje.Domain.Acceso;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Ghips.Autotriaje.BaseDatos;

/// <summary>
/// Crea al primer administrador del sistema. Si ya existe, le cambia la contraseña y lo reactiva:
/// es también la forma de recuperar el acceso cuando nadie recuerda la clave.
/// </summary>
public static class ComandoAdministrador
{
    public static async Task<int> EjecutarAsync(string cadenaConexion, string nombreUsuario, TextReader entrada, TextWriter salida)
    {
        var usuario = nombreUsuario.Trim();

        if (usuario.Length is 0 or > 50)
        {
            await salida.WriteLineAsync("El nombre de usuario debe tener entre 1 y 50 caracteres.");
            return 1;
        }

        await salida.WriteAsync($"Contraseña para '{usuario}' (mínimo {PoliticaClave.LongitudMinima} caracteres): ");
        var clave = LeerClave(entrada);
        await salida.WriteLineAsync();

        if (PoliticaClave.Revisar(clave, usuario) is { } error)
        {
            await salida.WriteLineAsync(error.Mensaje);
            return 1;
        }

        await salida.WriteAsync("Repítala: ");
        var repetida = LeerClave(entrada);
        await salida.WriteLineAsync();

        if (clave != repetida)
        {
            await salida.WriteLineAsync("Las contraseñas no coinciden.");
            return 1;
        }

        await GuardarAsync(cadenaConexion, usuario, clave);
        await salida.WriteLineAsync($"Listo: '{usuario}' puede iniciar sesión como administrador.");
        return 0;
    }

    private static async Task GuardarAsync(string cadenaConexion, string usuario, string clave)
    {
        // El mismo formato y número de iteraciones que usa la API (ProtectorClaves).
        var protector = new PasswordHasher<string>(
            Options.Create(new PasswordHasherOptions { IterationCount = 210_000 }));

        await using var conexion = new SqlConnection(cadenaConexion);
        await conexion.OpenAsync();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;

            UPDATE dbo.UsuariosAutotriaje WITH (UPDLOCK, HOLDLOCK)
            SET ClaveHash = @ClaveHash, Rol = N'Administrador', Activo = 1, Sello = NEWID(),
                IntentosFallidos = 0, BloqueadoHastaUtc = NULL
            WHERE NombreUsuario = @Usuario;

            IF @@ROWCOUNT = 0
                INSERT INTO dbo.UsuariosAutotriaje (NombreUsuario, NombreCompleto, ClaveHash, Rol, FechaCreacionUtc)
                VALUES (@Usuario, @Usuario, @ClaveHash, N'Administrador', SYSUTCDATETIME());

            COMMIT TRANSACTION;
            """;
        comando.Parameters.AddWithValue("@Usuario", usuario);
        comando.Parameters.AddWithValue("@ClaveHash", protector.HashPassword(usuario, clave));
        await comando.ExecuteNonQueryAsync();
    }

    private static string LeerClave(TextReader entrada)
    {
        if (Console.IsInputRedirected || !ReferenceEquals(entrada, Console.In))
        {
            return entrada.ReadLine() ?? "";
        }

        // No muestra lo que se escribe.
        var clave = new StringBuilder();

        while (Console.ReadKey(intercept: true) is { Key: not ConsoleKey.Enter } tecla)
        {
            if (tecla.Key == ConsoleKey.Backspace)
            {
                clave.Length = Math.Max(0, clave.Length - 1);
            }
            else if (!char.IsControl(tecla.KeyChar))
            {
                clave.Append(tecla.KeyChar);
            }
        }

        return clave.ToString();
    }
}
