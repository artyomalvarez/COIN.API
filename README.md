# COIN API

API REST para administrar proyectos y tareas. Está organizada en capas (API, Application, Domain e Infrastructure) y utiliza PostgreSQL con Entity Framework Core.

## Requisitos para ejecutarla

- .NET SDK 10
- PostgreSQL 15 o posterior

Configura tu conexión local usando User Secrets (no guardes contraseñas en el repositorio). En Azure, guarda la cadena como configuración de la aplicación.

```text
Host=localhost;Port=5432;Database=coindb;Username=postgres;Password=TU_PASSWORD
```

Crear la base de datos en PostgreSQL:

```sql
CREATE DATABASE coindb;
```

Guarda tu conexión local de forma privada:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=coindb;Username=postgres;Password=TU_PASSWORD" --project src/COIN.API
```

Instala la herramienta de EF Core de la misma versión mayor que la aplicación, crea las tablas y ejecuta la API:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=coindb;Username=postgres;Password=TU_PASSWORD"
dotnet ef database update --project src/COIN.Infrastructure --startup-project src/COIN.API
dotnet run --project src/COIN.API
```

En local, Swagger está disponible en `/swagger`.

## Rutas principales

| Método | Ruta | Acción |
|---|---|---|
| POST | `/api/proyectos` | Crear proyecto, opcionalmente con tareas iniciales |
| GET | `/api/proyectos` | Listar proyectos con porcentaje de avance |
| GET | `/api/proyectos/{id}` | Consultar proyecto |
| PUT | `/api/proyectos/{id}` | Editar proyecto |
| DELETE | `/api/proyectos/{id}` | Eliminar proyecto si todas sus tareas están completadas |
| GET | `/api/proyectos/{id}/tareas` | Listar y filtrar tareas de un proyecto |
| POST | `/api/proyectos/{id}/tareas` | Crear tarea dentro del proyecto |
| GET | `/api/tareas?estado=Pendiente&prioridad=Alta` | Filtrar tareas |
| GET | `/api/tareas/vencidas` | Consultar vencidas no completadas |
| GET | `/api/tareas/{id}` | Consultar tarea |
| PUT | `/api/tareas/{id}` | Editar tarea |
| PUT | `/api/tareas/{id}/estado` | Cambiar estado |
| DELETE | `/api/tareas/{id}` | Eliminar tarea |

Los valores de estado son `Pendiente`, `EnProgreso` y `Completada`; prioridad acepta `Baja`, `Media` y `Alta`. Para cambiar un estado, envía `{"estado":"EnProgreso"}`.

## Azure y GitHub Actions

El workflow `.github/workflows/ci-cd.yml` restaura, compila, ejecuta las pruebas y publica el artefacto. Para el despliegue configura en el repositorio los secretos `AZURE_WEBAPP_NAME` y `AZURE_WEBAPP_PUBLISH_PROFILE`; el despliegue ocurre en `main`.

En la configuración de Azure App Service agrega:

- `ConnectionStrings__DefaultConnection`: cadena de Azure Database for PostgreSQL, incluyendo `SSL Mode=Require`.
- `Database__ApplyMigrationsOnStartup`: `true` para aplicar las migraciones al iniciar la app.
- `Swagger__Enabled`: `true` si necesitas exponer Swagger en producción.

El workflow despliega la API, pero no crea los recursos de Azure ni permite verificar el despliegue hasta que existan la suscripción, la base de datos, el App Service y los secretos del repositorio. La evidencia del pipeline se consulta en la pestaña **Actions** una vez ejecutado en GitHub.
