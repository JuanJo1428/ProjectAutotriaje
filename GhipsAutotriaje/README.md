# GHIPS Autotriaje

Sistema de autotriaje para urgencias. Reemplaza a la aplicación Web Forms de `AppAutotriajeProject`
con una API en .NET 10 y, más adelante, un front en Angular.

| Carpeta | Contenido |
|---|---|
| `backend/` | API y sus pruebas |
| `despliegue/` | Archivos para instalar el sistema en la máquina de un cliente |
| `docs/decisiones/` | Decisiones de arquitectura y su porqué |

## Ejecutar en desarrollo

Requiere el SDK de .NET 10. Los comandos se ejecutan desde `backend/`.

Guarde la conexión a la base de datos (solo la primera vez). Queda en su equipo, fuera del repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:GhipsAutotriaje" "Server=...;Database=...;User ID=...;Password=..." --project src/Ghips.Autotriaje.Api
```

Inicie la API:

```bash
dotnet run --project src/Ghips.Autotriaje.Api
```

La documentación interactiva queda en <http://localhost:5080/documentacion>.

Ejecute las pruebas (no necesitan base de datos):

```bash
dotnet test
```

## Capas

```
Api  ->  Infrastructure  ->  Application  ->  Domain
```

| Capa | Responsabilidad |
|---|---|
| `Domain` | Reglas de negocio y clínicas. Sin dependencias. |
| `Application` | Casos de uso y contratos que necesita de afuera. Vacía hasta la fase 3. |
| `Infrastructure` | SQL Server, Gemini, GHIPS. |
| `Api` | HTTP: rutas, validación, errores y seguridad. |

Las pruebas de `Architecture.Tests` fallan si una capa depende de la que no debe, o si un controlador
no declara quién puede usarlo.

## Convenciones

- **Datos de pacientes:** nunca en logs, mensajes de error ni URLs. Para buscar por documento se usa `POST`.
- **Errores:** todos salen con el mismo formato e incluyen `codigo` (para el front) y `traceId` (para ubicarlos en los logs).
  Una situación esperada se devuelve con `Resultado<T>`; las excepciones son para fallas inesperadas.
- **Secretos:** nunca en `appsettings.json`.
- **Dependencias:** las versiones se definen solo en `backend/Directory.Packages.props`. La compilación falla si
  una tiene una vulnerabilidad conocida.

## Instalar en un cliente

Cada cliente o sede tiene su propia máquina virtual y su propia base de datos.

1. Copie la carpeta `despliegue/` y cree el archivo `.env` a partir de `.env.ejemplo`.
2. Cargue la imagen `ghips-autotriaje-api` de la versión que se va a instalar.
3. Inicie con `docker compose up -d --no-build`.

| Dirección | Para qué sirve |
|---|---|
| `/salud/vivo` | El proceso está corriendo |
| `/salud/listo` | Además, puede usar la base de datos. Es la que debe vigilar el monitoreo |
| `/api/v1/sistema` | Versión instalada |

La API solo escucha dentro de la máquina. Falta definir el proxy con HTTPS que irá delante.
