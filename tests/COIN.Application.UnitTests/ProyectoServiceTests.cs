using COIN.Application.Dtos.Proyectos;
using COIN.Application.Interfaces;
using COIN.Application.Services;
using COIN.Domain.Entities;
using Xunit;

namespace COIN.Application.UnitTests;

public class ProyectoServiceTests
{
    [Fact]
    public async Task CrearProyectoAsync_GuardaProyectoYDevuelvePorcentajeDeAvance()
    {
        var repository = new ProyectoRepositoryStub();
        var service = new ProyectoService(repository);
        var inicio = DateTime.UtcNow.AddDays(-1);
        var request = new CrearProyectoRequest(
            "Proyecto",
            "Descripción",
            inicio,
            inicio.AddDays(10),
            [
                new("Tarea completada", "Descripción", Prioridad.Alta, inicio.AddDays(2)),
                new("Tarea pendiente", "Descripción", Prioridad.Media, inicio.AddDays(3))
            ]);

        var result = await service.CrearProyectoAsync(request);
        var savedProject = Assert.IsType<Proyecto>(repository.Proyecto);

        Assert.Equal(savedProject.Id, result.Id);
        Assert.Equal("Proyecto", result.Nombre);
        Assert.Equal(0m, result.PorcentajeAvance);
        Assert.Equal(2, savedProject.Tareas.Count);
    }

    [Fact]
    public async Task ObtenerTodosAsync_CalculaAvanceConTareasCompletadas()
    {
        var inicio = DateTime.UtcNow.AddDays(-1);
        var proyecto = new Proyecto(Guid.NewGuid(), "Proyecto", "Descripción", inicio, inicio.AddDays(10));
        proyecto.AgregarTarea("Completada", "Descripción", Prioridad.Alta, inicio.AddDays(2));
        proyecto.AgregarTarea("Pendiente", "Descripción", Prioridad.Media, inicio.AddDays(3));
        proyecto.Tareas[0].CambiarEstado(EstadoTarea.Completada);
        var repository = new ProyectoRepositoryStub { Proyecto = proyecto };
        var service = new ProyectoService(repository);

        var result = await service.ObtenerTodosAsync();

        Assert.Equal(50m, Assert.Single(result).PorcentajeAvance);
    }

    private sealed class ProyectoRepositoryStub : IProyectoRepository
    {
        public Proyecto? Proyecto { get; set; }

        public Task<Proyecto?> ObtenerPorIdAsync(Guid id) =>
            Task.FromResult(Proyecto?.Id == id ? Proyecto : null);

        public Task<IEnumerable<Proyecto>> ObtenerTodosAsync() =>
            Task.FromResult<IEnumerable<Proyecto>>(Proyecto is null ? [] : [Proyecto]);

        public Task AgregarAsync(Proyecto proyecto)
        {
            Proyecto = proyecto;
            return Task.CompletedTask;
        }

        public Task ActualizarAsync(Proyecto proyecto)
        {
            Proyecto = proyecto;
            return Task.CompletedTask;
        }

        public Task EliminarAsync(Proyecto proyecto)
        {
            Proyecto = null;
            return Task.CompletedTask;
        }

        public Task<bool> ExisteAsync(Guid id) => Task.FromResult(Proyecto?.Id == id);
    }
}
