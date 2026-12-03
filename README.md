# Proyecto PIA · SpotifyApp

Solución .NET con API REST protegida por JWT y clientes WPF, MAUI y consola. Todos los clientes trabajan contra la API; el backend selecciona el repositorio activo.

## Inicio rápido

1. Instala .NET 10 y configura una clave JWT segura de al menos 32 bytes antes de iniciar la API: `dotnet user-secrets set "Jwt:Key" "<clave-segura>" --project Proyecto.API` o mediante `Jwt__Key`. Nunca guardes esta clave en el repositorio. Si se utilizó alguna credencial que estuvo guardada en el repositorio, rótala; para JWT, vuelve a iniciar sesión y obtén tokens nuevos.
2. Ejecuta la API: `dotnet run --project Proyecto.API --launch-profile https`.
3. Inicia `Proyecto.WPF` desde Visual Studio o con `dotnet run --project Proyecto.WPF`. Registra un usuario en la pantalla de acceso.
4. Para la aplicación de consola, ejecuta `dotnet run --project Proyecto.Consola`. El valor predeterminado es `https://localhost:7257/`; puedes cambiarlo con `PROYECTO_API_URL`. Confía el certificado de desarrollo de HTTPS si el sistema lo solicita.
5. `Proyecto.MAUI` proporciona el cliente móvil con autenticación, CRUD de canciones y chat MCP; ejecútalo desde Visual Studio con el destino MAUI instalado.

El modo inicial configurado en `Proyecto.API/appsettings.json` es `DataSet`, por lo que las operaciones de canciones y el registro/inicio de sesión funcionan en memoria sin MySQL. Esos datos se pierden al detener la API. La configuración de MySQL no incluye contraseña; antes de activar ese modo, configura `ConnectionStrings:MySql` localmente mediante `dotnet user-secrets set "ConnectionStrings:MySql" "<cadena-de-conexion>" --project Proyecto.API` o la variable `ConnectionStrings__MySql`.

## Persistencia y carga del dataset

- En Gestión musical, pulsa **Modo: DataSet / Modo: MySQL** para cambiar el repositorio.
- La pantalla **Configuración** permite importar `dataset.csv` desde la raíz del proyecto o elegir otro CSV; también permite cambiar entre DataSet y MySQL.
- El importador admite el Spotify Tracks Dataset y conserva el identificador de fila (`DatasetId`), `track_id`, el álbum, el género y las características musicales, además de las columnas habituales. Omite las filas sin título o artista.
- La migración conserva filas distintas aunque compartan artista y título, usa el identificador de fila para que la importación y migración sean repetibles, y mantiene las canciones preexistentes en MySQL. Cambiar al modo MySQL desde la interfaz también migra los datos activos.
- El modo MySQL aplica las migraciones EF Core automáticamente. Configura la versión del servidor en `Persistence:MySqlServerVersion` si difiere de la predeterminada.

## MCP

La API publica el servidor MCP autenticado en `/mcp`; el cliente WPF y el de consola envían el JWT y llaman a la herramienta `consultar_canciones`. `Persistence:Router` admite `Rules` (reglas de consulta) o `Llm` (reglas primero y, si no resuelven la pregunta, un modelo compatible con OpenAI). Para el segundo modo configura `LLM_API_URL`, `LLM_MODEL` y, si procede, `LLM_API_KEY` en el entorno de la API.
