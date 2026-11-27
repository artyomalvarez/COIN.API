using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using COIN.Application.Dtos.Proyectos;
using COIN.Application.Dtos.Tareas;
using Xunit;

namespace COIN.Api.IntegrationTests;

public class ProjectsAndTasksApiTests : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public ProjectsAndTasksApiTests(ApiFactory factory)
    {
        _client = factory.Client;
    }

    [Fact]
    public async Task Proyectos_CreaConsultaActualizaYEliminaProyecto()
    {
        var now = DateTime.UtcNow;
        var createResponse = await _client.PostAsJsonAsync("/api/v1/proyectos", new
        {
            nombre = "Integración",
            descripcion = "Prueba de integración",
            fechaInicio = now,
            fechaFin = now.AddDays(10),
            tareas = Array.Empty<object>()
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var proyecto = await createResponse.Content.ReadFromJsonAsync<ProyectoResponse>();
        Assert.NotNull(proyecto);
        Assert.Equal("Integración", proyecto.Nombre);

        var getResponse = await _client.GetAsync($"/api/v1/proyectos/{proyecto.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/proyectos/{proyecto.Id}", new
        {
            nombre = "Proyecto actualizado",
            descripcion = "Actualizado",
            fechaInicio = now,
            fechaFin = now.AddDays(20)
        });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/proyectos/{proyecto.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Tareas_FiltraPorEstadoYPrioridad_CambiaEstado_YListaVencidas()
    {
        var now = DateTime.UtcNow;
        var projectResponse = await _client.PostAsJsonAsync("/api/v1/proyectos", new
        {
            nombre = "Proyecto de tareas",
            descripcion = "Pruebas de tareas",
            fechaInicio = now.AddDays(-10),
            fechaFin = now.AddDays(10),
            tareas = new[]
            {
                new
                {
                    titulo = "Tarea vencida",
                    descripcion = "Pendiente",
                    prioridad = "Alta",
                    fechaLimite = now.AddDays(-1)
                }
            }
        });
        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);
        var project = await projectResponse.Content.ReadFromJsonAsync<ProyectoResponse>();
        Assert.NotNull(project);

        var filtered = await _client.GetFromJsonAsync<List<TareaResponse>>(
            $"/api/v1/proyectos/{project.Id}/tareas?estado=Pendiente&prioridad=Alta", JsonOptions);
        var overdue = await _client.GetFromJsonAsync<List<TareaResponse>>("/api/v1/tareas/vencidas", JsonOptions);
        Assert.NotNull(filtered);
        Assert.NotNull(overdue);
        var task = Assert.Single(filtered);
        Assert.Contains(overdue, item => item.Id == task.Id);

        var statusResponse = await _client.PutAsJsonAsync($"/api/v1/tareas/{task.Id}/estado",
            new { estado = "Completada" });
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        overdue = await _client.GetFromJsonAsync<List<TareaResponse>>("/api/v1/tareas/vencidas", JsonOptions);
        Assert.NotNull(overdue);
        Assert.DoesNotContain(overdue, item => item.Id == task.Id);
    }

    [Fact]
    public async Task Tareas_CreaConsultaActualizaYEliminaTarea()
    {
        var now = DateTime.UtcNow;
        var projectResponse = await _client.PostAsJsonAsync("/api/v1/proyectos", new
        {
            nombre = "CRUD de tarea",
            descripcion = "Proyecto para la prueba",
            fechaInicio = now,
            fechaFin = now.AddDays(10),
            tareas = Array.Empty<object>()
        });
        var project = await projectResponse.Content.ReadFromJsonAsync<ProyectoResponse>();
        Assert.NotNull(project);

        var createResponse = await _client.PostAsJsonAsync($"/api/v1/proyectos/{project.Id}/tareas", new
        {
            titulo = "Tarea CRUD",
            descripcion = "Inicial",
            prioridad = "Baja",
            fechaLimite = now.AddDays(2)
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var task = await createResponse.Content.ReadFromJsonAsync<TareaResponse>(JsonOptions);
        Assert.NotNull(task);

        var getResponse = await _client.GetAsync($"/api/v1/tareas/{task.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var tasksForProject = await _client.GetFromJsonAsync<List<TareaResponse>>(
            $"/api/v1/tareas?proyectoId={project.Id}", JsonOptions);
        Assert.NotNull(tasksForProject);
        Assert.Contains(tasksForProject, item => item.Id == task.Id);

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/tareas/{task.Id}", new
        {
            titulo = "Tarea actualizada",
            descripcion = "Actualizada",
            prioridad = "Alta",
            fechaLimite = now.AddDays(3)
        });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/tareas/{task.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task EliminarProyecto_ConTareasPendientes_RespondeBadRequest()
    {
        var now = DateTime.UtcNow;
        var response = await _client.PostAsJsonAsync("/api/v1/proyectos", new
        {
            nombre = "No eliminar",
            descripcion = "Debe conservarse mientras tenga tareas",
            fechaInicio = now,
            fechaFin = now.AddDays(10),
            tareas = new[]
            {
                new
                {
                    titulo = "Pendiente",
                    descripcion = "No completada",
                    prioridad = "Media",
                    fechaLimite = now.AddDays(2)
                }
            }
        });
        var proyecto = await response.Content.ReadFromJsonAsync<ProyectoResponse>();
        Assert.NotNull(proyecto);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/proyectos/{proyecto.Id}");

        Assert.Equal(HttpStatusCode.BadRequest, deleteResponse.StatusCode);
    }
}
