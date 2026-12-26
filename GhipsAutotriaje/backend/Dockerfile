# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /codigo

COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/ src/

RUN dotnet publish src/Ghips.Autotriaje.Api -c Release -o /publicado/api \
    && dotnet publish src/Ghips.Autotriaje.BaseDatos -c Release -o /publicado/base-datos \
    && mkdir /claves

# Imágenes mínimas: sin terminal ni gestor de paquetes, y corren con un usuario sin privilegios.
# La variante "extra" incluye ICU, que el conector de SQL Server necesita.

# Actualiza la base de datos y termina. Se construye con: docker build --target base-datos .
FROM mcr.microsoft.com/dotnet/runtime:10.0-noble-chiseled-extra AS base-datos
WORKDIR /app
COPY --from=compilacion /publicado/base-datos .
ENTRYPOINT ["dotnet", "Ghips.Autotriaje.BaseDatos.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS api
WORKDIR /app
COPY --from=compilacion /publicado/api .
# Claves que cifran las sesiones. Debe ser un volumen: si se pierden, todos tienen que volver a iniciar sesión.
COPY --from=compilacion --chown=$APP_UID:$APP_UID /claves /claves
ENV CarpetaClavesSesion=/claves
VOLUME /claves
EXPOSE 8080
ENTRYPOINT ["dotnet", "Ghips.Autotriaje.Api.dll"]
