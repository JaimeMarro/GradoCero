# GradoCero

Biblioteca de alabanzas pensada para tecladistas: guarda grados, calcula acordes en doce tonalidades y ofrece una partitura clara para ensayar y compartir.

## Requisitos

- .NET 10 SDK
- SQL Server para desarrollo local o PostgreSQL en producción

## Configuración

El acceso de administración no tiene credenciales predeterminadas. Define `ADMIN_USERNAME` y `ADMIN_PASSWORD` como variables de entorno antes de iniciar la aplicación.

En desarrollo, configura `ConnectionStrings__DefaultConnection` con la cadena de SQL Server. En producción, configura `DATABASE_URL` con la URL de PostgreSQL que entrega el proveedor.

### Si olvidaste la contraseña de administración

Esta versión no trae contraseña predeterminada. La versión antigua llegó a incluir `admin` / `4321` en el código, pero esas credenciales se retiraron y ya no funcionan. El usuario y la clave actuales se leen de `ADMIN_USERNAME` y `ADMIN_PASSWORD`; la contraseña no se guarda en la base de datos ni se puede recuperar desde el repositorio.

- En Windows, revisa las variables de entorno del usuario y del sistema, o la configuración de ejecución que uses desde tu IDE. Puedes comprobar la sesión actual en PowerShell con `$env:ADMIN_USERNAME` y `$env:ADMIN_PASSWORD`; no compartas una captura que muestre la clave.
- En Railway, abre el servicio de la aplicación y revisa **Variables**. Si no las recuerdas o no están definidas, crea valores nuevos para ambas y reinicia o vuelve a desplegar el servicio.
- Para desarrollo local, define nuevas variables en la misma ventana de PowerShell antes de ejecutar la aplicación:

```powershell
$env:ADMIN_USERNAME = "admin"
$env:ADMIN_PASSWORD = "escribe-aqui-una-clave-nueva"
```

Estas variables solo duran mientras siga abierta esa sesión de PowerShell. El repositorio no incluye ninguna clave lista para usar.

## Ejecutar en Windows

Desde la carpeta raíz del repositorio, abre PowerShell y ejecuta:

```powershell
cd D:\ProyectosJaime\GradoCeroV1
dotnet --list-sdks
dotnet restore .\GradoCeroV1\GradoCeroV1.csproj
$env:ADMIN_USERNAME = "admin"
$env:ADMIN_PASSWORD = "escribe-aqui-una-clave-nueva"
dotnet run --project .\GradoCeroV1\GradoCeroV1.csproj
```

El proyecto requiere el SDK de .NET 10 y que la instancia de SQL Server indicada en `GradoCeroV1/appsettings.json` esté encendida y accesible. Al iniciar, la aplicación aplica las migraciones pendientes. Abre la dirección que muestra la consola; el perfil HTTP actual usa `http://localhost:5181` y el perfil HTTPS `https://localhost:7191`.

```powershell
$env:ADMIN_USERNAME = "tu-usuario"
$env:ADMIN_PASSWORD = "una-clave-larga"
$env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=GradoCero;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project GradoCeroV1/GradoCeroV1.csproj
```

La aplicación aplica las migraciones al arrancar. La migración de V2 conserva las alabanzas existentes y traduce el modo anterior a `Mayor` o `MenorArmonico`; las nuevas columnas agregan tono recomendado, video, puntuación y fecha de incorporación.

## Marcadores de acorde

Escribe el marcador inmediatamente antes de la sílaba donde debe aparecer el acorde.

| Marcador | Significado |
| --- | --- |
| `{1}` | Triada propia del grado I |
| `{3M}` | Grado III con triada mayor |
| `{1:maj7}` | Grado I con séptima mayor |
| `{1:m7}` | Grado I con séptima menor |
| `{5:9}` | Grado V con novena |
| `{1:sus4}` | Grado I suspendido en cuarta |

También se admiten `5`, `7`, `mMaj7`, `7#5`, `maj7#5`, `dim7`, `m7b5`, `6`, `m6`, `6/9`, `m6/9`, `maj9`, `m9`, `mMaj9`, `add9`, `sus2`, `sus4`, `7sus4`, `7b9`, `7#9`, `7#11`, `7b13`, `11`, `m11` y `13` después de dos puntos. El visor puede mostrarlos como grados, como acordes en cualquier tono o dejar visible solo la letra. Al pulsar un acorde aparece un teclado de dos octavas con sus notas resaltadas.

## Escalas disponibles

- Mayor
- Menor natural
- Menor combinada (menor natural con dominante mayor)
- Menor melódica ascendente
- Menor armónica

Las escalas se generan por intervalos, de modo que las doce tonalidades comparten la misma lógica musical.

## Experiencia

La biblioteca incluye búsqueda de títulos y artistas sin distinguir tildes, colecciones por popularidad, fecha y modo, tema claro/oscuro, copia de letra con o sin acordes y enlace opcional a YouTube. Cada navegador puede apoyar una canción una vez; el total queda guardado en la base de datos.

El área de administración usa una cookie segura, protección antifalsificación y credenciales de entorno. Desde el estudio se pueden añadir y editar canciones con vista previa, y eliminar con confirmación.

Los recursos visuales se guardan en `GradoCeroV1/wwwroot/images`; la imagen principal se generó con Magnific y el logotipo está disponible como SVG local.
