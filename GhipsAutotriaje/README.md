# GHIPS Autotriaje

Sistema de autotriaje para urgencias. Reemplaza a la aplicación Web Forms de `AppAutotriajeProject`
con una API en .NET 10 y un front en Angular.

| Carpeta | Contenido |
|---|---|
| `backend/` | API, base de datos y sus pruebas |
| `frontend/` | Pantallas: quiosco, sala de espera y usuarios |
| `despliegue/` | Archivos para instalar el sistema en la máquina de un cliente |
| `docs/decisiones/` | Decisiones de arquitectura y su porqué |

## Ejecutar en desarrollo

### API

Requiere el SDK de .NET 10. Los comandos se ejecutan desde `backend/`.

Guarde la conexión a la base de datos (solo la primera vez). Queda en su equipo, fuera del repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:GhipsAutotriaje" "Server=...;Database=...;User ID=...;Password=..." --project src/Ghips.Autotriaje.Api
```

Cree o actualice las tablas y los procedimientos de esa base:

```bash
dotnet run --project src/Ghips.Autotriaje.BaseDatos
```

Cree su usuario administrador. Pide la contraseña sin mostrarla; si el usuario ya existe, se la cambia:

```bash
dotnet run --project src/Ghips.Autotriaje.BaseDatos -- administrador admin
```

Inicie la API:

```bash
dotnet run --project src/Ghips.Autotriaje.Api
```

La documentación interactiva queda en <http://localhost:5080/documentacion>. Para probar las operaciones, ejecute
primero `POST /api/v1/sesion`: el navegador guarda la sesión y la usa en las demás.

Ejecute las pruebas:

```bash
dotnet test
```

Las de `BaseDatos.Tests` e `Integracion.Tests` levantan un SQL Server desechable, así que necesitan Docker. Sin Docker, defina
`GHIPS_PRUEBAS_SQL` con la conexión a un SQL Server **de desarrollo**, por ejemplo LocalDB: crean y borran
bases temporales `GhipsPrueba_*` y no tocan las demás.

### Front

Requiere [Node.js 24](https://nodejs.org) y la API corriendo. Los comandos se ejecutan desde `frontend/`.

Instale las dependencias (la primera vez y cuando cambien):

```bash
npm ci
```

Inicie el front y abra <http://localhost:4200>:

```bash
npm start
```

Entre con el administrador y, en **Usuarios**, cree uno con rol `Quiosco` para la tablet.

Para probar desde una tablet en la misma red, use este comando y abra `https://IP-DE-SU-EQUIPO:4200`. El navegador
avisará que el certificado no es de confianza: es temporal, solo para pruebas.

```bash
npm run start:tableta
```

Ejecute las pruebas con `npm test` y corrija el formato con `npm run formato`.

## Pantallas

| Dirección | Quién la usa |
|---|---|
| `/quiosco` | El paciente, en la tablet. También el personal, para registrar a alguien |
| `/sala-espera` | Personal y administradores |
| `/usuarios` | Administradores |

En la tablet, el rol `Quiosco` no tiene un botón visible para cerrar la sesión: mantenga oprimido el logo GHIPS dos segundos.

| Carpeta de `frontend/src/app` | Contenido |
|---|---|
| `nucleo/` | Conexión con la API, sesión y permisos |
| `compartido/` | Íconos, ventanas y fechas |
| `acceso/` | Inicio de sesión |
| `quiosco/` | Registro del paciente. `registro.ts` tiene el orden de los pasos |
| `personal/` | Sala de espera, usuarios y cambio de contraseña |

## Capas de la API

```
Api  ->  Infrastructure  ->  Application  ->  Domain
```

| Capa | Responsabilidad |
|---|---|
| `Domain` | Reglas de negocio y clínicas. Sin dependencias. |
| `Application` | Casos de uso y contratos que necesita de afuera. |
| `Infrastructure` | SQL Server, Gemini, GHIPS. |
| `Api` | HTTP: rutas, validación, errores y seguridad. |

Las pruebas de `Architecture.Tests` fallan si una capa depende de la que no debe, o si un controlador
no declara quién puede usarlo.

## Operaciones de la API

Todas están bajo `/api/v1` y exigen sesión, salvo `sistema` e iniciar sesión.

| Operación | Para qué sirve | Quiosco | Personal | Administrador |
|---|---|:-:|:-:|:-:|
| `sesion` | Iniciar, consultar y cerrar sesión; cambiar la contraseña propia | ✔ | ✔ | ✔ |
| `catalogos/tipos-documento`, `catalogos/generos` | Listas del formulario | ✔ | ✔ | ✔ |
| `pacientes/consulta` | Buscar por documento | ✔ | ✔ | ✔ |
| `pacientes/cedula-escaneada` | Interpretar la lectura del escáner | ✔ | ✔ | ✔ |
| `pacientes` | Guardar los datos confirmados | ✔ | ✔ | ✔ |
| `atenciones` | Registrar la llegada | ✔ | ✔ | ✔ |
| `sala-espera` | Ver a quienes esperan y sus respuestas | | ✔ | ✔ |
| `usuarios` | Crear y administrar usuarios | | | ✔ |

## Base de datos

`src/Ghips.Autotriaje.BaseDatos` es un programa que lleva una base a la versión actual. Se puede ejecutar varias veces;
si algo falla, la base queda como estaba.

| Carpeta | Cómo se usa |
|---|---|
| `Cambios/` | Tablas, índices y permisos. Cada archivo se aplica una sola vez. **Nunca edite uno ya publicado:** agregue otro con el número siguiente |
| `Procedimientos/` | Un archivo por procedimiento. Se vuelven a crear siempre, así que se editan directamente |

- Las tablas son las mismas de la aplicación anterior. En una base que ya las tiene no se modifican, y esa aplicación
  sigue funcionando sobre ella.
- Los procedimientos están en el esquema `autotriaje`. La API usa el rol `ghips_api`, que solo puede ejecutarlos.
- Una base nueva queda con los catálogos vacíos (tipos de documento, géneros y reglas del pretriaje): falta incluirlos.

## Convenciones

- **Datos de pacientes:** nunca en logs, mensajes de error ni URLs. Para buscar por documento se usa `POST`.
- **Errores:** todos salen con el mismo formato e incluyen `codigo` (para el front) y `traceId` (para ubicarlos en los logs).
  Una situación esperada se devuelve con `Resultado<T>`; las excepciones son para fallas inesperadas.
- **Secretos:** nunca en `appsettings.json`.
- **Dependencias:** las versiones se definen solo en `backend/Directory.Packages.props`. La compilación falla si
  una tiene una vulnerabilidad conocida.
- **Permisos:** el front oculta lo que cada rol no usa, pero quien protege la información es la API.

## Instalar en un cliente

Cada cliente o sede tiene su propia máquina virtual y su propia base de datos.

1. Copie la carpeta `despliegue/` y cree el archivo `.env` a partir de `.env.ejemplo`.
2. Cargue las imágenes `ghips-autotriaje-web`, `ghips-autotriaje-api` y `ghips-autotriaje-base-datos` de la versión que se va a instalar.
3. Haga una copia de seguridad de la base, si ya existe.
4. Actualice la base: `docker compose run --rm base-datos`.
5. Solo la primera vez, cree el usuario de la API en esa base:

   ```sql
   CREATE USER ghips_autotriaje_api WITH PASSWORD = '...'; -- En SQL Server propio: CREATE LOGIN y luego CREATE USER ... FOR LOGIN
   ALTER ROLE ghips_api ADD MEMBER ghips_autotriaje_api;
   ```

6. Solo la primera vez, cree al administrador: `docker compose run --rm base-datos administrador admin`.
   Sirve también para recuperar el acceso si se olvida la contraseña.
7. Inicie con `docker compose up -d --no-build`.
8. En cada tablet abra la dirección del sistema e inicie sesión con un usuario `Quiosco`. Después de actualizar la
   versión, recargue la página en las tablets.

| Dirección | Para qué sirve |
|---|---|
| `/salud/vivo` | El proceso está corriendo |
| `/salud/listo` | Además, puede usar la base de datos. Es la que debe vigilar el monitoreo |
| `/api/v1/sistema` | Versión instalada |

El sistema solo escucha dentro de la máquina. Falta definir el proxy con HTTPS que irá delante; sin él los navegadores
no guardan la sesión, salvo en `localhost`.
