using COIN.Domain.Entities;
using COIN.Domain.Exceptions;
using Xunit;

namespace COIN.Domain.Tests;

public class ProyectoTests
{
    [Fact]
    public void CalcularPorcentajeAvance_UsaTareasCompletadas()
    {
        var proyecto = CrearProyecto();
        proyecto.AgregarTarea("Terminar diseño", "", Prioridad.Alta, DateTime.UtcNow);
        proyecto.AgregarTarea("Revisar diseño", "", Prioridad.Media, DateTime.UtcNow);
        proyecto.Tareas[0].CambiarEstado(EstadoTarea.Completada);

        Assert.Equal(50m, proyecto.CalcularPorcentajeAvance());
    }

    [Fact]
    public void ValidarParaEliminacion_RechazaTareasNoCompletadas()
    {
        var proyecto = CrearProyecto();
        proyecto.AgregarTarea("Tarea pendiente", "", Prioridad.Baja, DateTime.UtcNow);

        Assert.Throws<DomainException>(proyecto.ValidarParaEliminacion);
    }

    [Fact]
    public void Actualizar_NoPermiteMoverInicioDespuesDeLaFechaLimiteDeUnaTarea()
    {
        var proyecto = CrearProyecto();
        var fechaLimite = DateTime.UtcNow.AddDays(2);
        proyecto.AgregarTarea("Tarea", "", Prioridad.Alta, fechaLimite);

        Assert.Throws<DomainException>(() =>
            proyecto.Actualizar("Proyecto editado", "", fechaLimite.AddDays(1), fechaLimite.AddDays(10)));
    }

    [Fact]
    public void EstaVencida_SoloMarcaTareasNoCompletadas()
    {
        var pendiente = new Tarea(Guid.NewGuid(), "Pendiente", "", Prioridad.Media,
            DateTime.UtcNow.AddDays(-1), Guid.NewGuid());
        var completada = new Tarea(Guid.NewGuid(), "Completada", "", Prioridad.Media,
            DateTime.UtcNow.AddDays(-1), Guid.NewGuid());
        completada.CambiarEstado(EstadoTarea.Completada);

        Assert.True(pendiente.EstaVencida());
        Assert.False(completada.EstaVencida());
    }

    [Fact]
    public void CrearProyecto_RechazaFechaFinalAnteriorAFechaInicial()
    {
        var inicio = DateTime.UtcNow;

        Assert.Throws<DomainException>(() =>
            new Proyecto(Guid.NewGuid(), "Proyecto", "", inicio, inicio.AddDays(-1)));
    }

    private static Proyecto CrearProyecto()
    {
        var hoy = DateTime.UtcNow;
        return new Proyecto(Guid.NewGuid(), "Proyecto de prueba", "", hoy, hoy.AddDays(10));
    }
}
