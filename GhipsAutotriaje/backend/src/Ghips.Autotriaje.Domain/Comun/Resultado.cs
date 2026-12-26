using System.Diagnostics.CodeAnalysis;

namespace Ghips.Autotriaje.Domain.Comun;

/// <summary>
/// Respuesta de una operación que puede fallar por una causa esperada.
/// Obliga a quien la recibe a revisar <see cref="EsExitoso"/> antes de usar el valor.
/// </summary>
public sealed class Resultado<T>
    where T : notnull
{
    private Resultado(T valor)
    {
        Valor = valor;
        EsExitoso = true;
    }

    private Resultado(Error error) => Error = error;

    [MemberNotNullWhen(true, nameof(Valor))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool EsExitoso { get; }

    public T? Valor { get; }

    public Error? Error { get; }

    public static implicit operator Resultado<T>(T valor) => new(valor);

    public static implicit operator Resultado<T>(Error error) => new(error);
}
