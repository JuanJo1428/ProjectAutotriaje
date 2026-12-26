namespace Ghips.Autotriaje.Domain.Acceso;

/// <summary>Qué puede hacer un usuario.</summary>
// Los nombres se guardan en la base de datos: no renombrar.
public enum Rol
{
    /// <summary>Equipo donde se registran los pacientes. No ve la sala de espera.</summary>
    Quiosco = 1,

    /// <summary>Personal de urgencias: registra pacientes y ve la sala de espera.</summary>
    Personal = 2,

    /// <summary>Todo lo anterior y la gestión de usuarios.</summary>
    Administrador = 3,
}
