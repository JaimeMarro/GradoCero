# GradoCero

Biblioteca de alabanzas pensada para tecladistas: guarda grados, calcula acordes en doce tonalidades y ofrece una partitura clara para ensayar y compartir.

## Requisitos

- .NET 10 SDK
- SQL Server para desarrollo local o PostgreSQL en producción

## Configuración

El acceso de administración no tiene credenciales predeterminadas. Define `ADMIN_USERNAME` y `ADMIN_PASSWORD` como variables de entorno antes de iniciar la aplicación.

En desarrollo, configura `ConnectionStrings__DefaultConnection` con la cadena de SQL Server. En producción, configura `DATABASE_URL` con la URL de PostgreSQL que entrega el proveedor.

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
