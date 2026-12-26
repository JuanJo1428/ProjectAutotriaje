using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Architecture.Tests;

public sealed class ControladoresTests
{
    private static readonly Type[] Controladores =
        [.. typeof(Program).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase)))];

    [Fact]
    public void TodoControlador_DeclaraQuienPuedeUsarlo()
    {
        Assert.NotEmpty(Controladores);

        var sinDeclarar = Controladores.Where(c =>
            c.GetCustomAttribute<AuthorizeAttribute>() is null
            && c.GetCustomAttribute<AllowAnonymousAttribute>() is null);

        Assert.Empty(sinDeclarar);
    }

    [Fact]
    public void TodoControlador_EstaBajoUnaVersionDeLaApi()
    {
        var sinVersion = Controladores.Where(c =>
            c.GetCustomAttribute<RouteAttribute>()?.Template.StartsWith("api/v1/", StringComparison.Ordinal) != true);

        Assert.Empty(sinVersion);
    }
}
