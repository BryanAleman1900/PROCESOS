# SIGCA – base de la aplicación (BISOFT-34)

ASP.NET Core MVC (.NET 8) + EF Core + SQLite. Datos ficticios únicamente.

## Ejecutar localmente
    dotnet restore
    dotnet run
Abrir la URL que indique la consola. La base `sigca.db` se crea y se llena sola al primer arranque
(para reiniciar los datos, borrar `sigca.db`).

## Ejecutar en contenedor desde WSL
Desde Ubuntu (WSL), en la carpeta del proyecto:

    docker compose up --build

Abrir http://localhost:8080. La base SQLite persiste en el volumen `sigca-data`.
Para detener el contenedor use `docker compose down`; para borrar también la base de datos use
`docker compose down -v`.

## Pruebas
Desde WSL, en la carpeta del proyecto, ejecutar las pruebas con el SDK .NET en un contenedor:

    docker run --rm -v "$PWD:/src" -w /src/tests/Sigca.Tests mcr.microsoft.com/dotnet/sdk:8.0 dotnet test

Usuarios demo (clave `Sigca2026!`): recepcion@horizonte.test, profesional@horizonte.test, coordinacion@horizonte.test

## Reparto de funcionalidades
| Funcionalidad | Historia | Responsable | Archivos a trabajar |
|---|---|---|---|
| Login y opciones por rol | HU-01 | José (ya en la base) | Controllers/AccountController.cs, Views/Account |
| Profesionales y disponibilidad (sin traslapes) | HU-02 | Jimmy | Controllers/DisponibilidadController.cs, Views/Disponibilidad |
| Pacientes y agendar cita sin doble reserva | HU-03 + HU-04 | Bryan | Controllers/PacientesController.cs, CitasController.cs, Views/Pacientes, Views/Citas |

Las entidades (Models/Entities.cs) y los datos semilla cubren las tres, así que se puede trabajar en paralelo.
Si cambian el modelo, borren `sigca.db`. Trabajen en ramas `feature/hu-0X` y revisen con PR (Definition of Done del Avance 2).

# PROCESOS
SIGCA: Sistema Integrado de Gestión de Citas y Agenda, desarrollado para el Centro Integral Horizonte, una organización privada de atención ambulatoria.
