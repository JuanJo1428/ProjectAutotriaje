using Ghips.Autotriaje.Application.Acceso;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Ghips.Autotriaje.Infrastructure.Seguridad;

/// <summary>Usa el algoritmo de ASP.NET Core Identity: PBKDF2 con SHA-512 y un valor aleatorio por contraseña.</summary>
internal sealed class ProtectorClaves : IProtectorClaves
{
    // Recomendación de OWASP para PBKDF2 con SHA-512. ComandoAdministrador usa el mismo valor.
    private const int Iteraciones = 210_000;

    private readonly PasswordHasher<string> _protector =
        new(Options.Create(new PasswordHasherOptions { IterationCount = Iteraciones }));

    public string Proteger(string clave) => _protector.HashPassword(string.Empty, clave);

    public bool Coincide(string claveHash, string clave) =>
        _protector.VerifyHashedPassword(string.Empty, claveHash, clave) != PasswordVerificationResult.Failed;
}
