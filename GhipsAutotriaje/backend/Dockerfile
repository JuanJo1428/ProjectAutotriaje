# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /codigo

COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/ src/

RUN dotnet publish src/Ghips.Autotriaje.Api -c Release -o /publicado

# Imagen mínima: sin terminal ni gestor de paquetes, y corre con un usuario sin privilegios.
# La variante "extra" incluye ICU, que el conector de SQL Server necesita.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra
WORKDIR /app
COPY --from=compilacion /publicado .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Ghips.Autotriaje.Api.dll"]
