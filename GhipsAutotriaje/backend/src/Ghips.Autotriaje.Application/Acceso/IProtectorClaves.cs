namespace Ghips.Autotriaje.Application.Acceso;

/// <summary>Convierte contraseñas en un valor que no se puede revertir. Es lo único que se guarda.</summary>
public interface IProtectorClaves
{
    string Proteger(string clave);

    bool Coincide(string claveHash, string clave);
}
