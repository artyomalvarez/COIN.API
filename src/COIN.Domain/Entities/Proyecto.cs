using System;
using System.Collections.Generic;
using System.Linq;
using COIN.Domain.Exceptions;

namespace COIN.Domain.Entities;

public class Proyecto
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public DateTime FechaInicio { get; private set; }
    public DateTime FechaFin { get; private set; }
    public List<Tarea> Tareas { get; private set; } = new();

    private Proyecto() { } // Para EF Core

    public Proyecto(Guid id, string nombre, string descripcion, DateTime fechaInicio, DateTime fechaFin)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del proyecto es obligatorio.");
        if (descripcion is null)
            throw new DomainException("La descripción del proyecto es obligatoria.");
        if (fechaInicio == default || fechaFin == default)
            throw new DomainException("Las fechas del proyecto son obligatorias.");
        if (fechaFin < fechaInicio)
            throw new DomainException("La fecha de fin no puede ser anterior a la fecha de inicio.");

        Id = id;
        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    public void Actualizar(string nombre, string descripcion, DateTime fechaInicio, DateTime fechaFin)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del proyecto es obligatorio.");
        if (descripcion is null)
            throw new DomainException("La descripción del proyecto es obligatoria.");
        if (fechaInicio == default || fechaFin == default)
            throw new DomainException("Las fechas del proyecto son obligatorias.");
        if (fechaFin < fechaInicio)
            throw new DomainException("La fecha de fin no puede ser anterior a la fecha de inicio.");
        if (Tareas.Any(t => t.FechaLimite < fechaInicio))
            throw new DomainException("El inicio del proyecto no puede ser posterior a la fecha límite de sus tareas.");

        Nombre = nombre;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    public void AgregarTarea(string titulo, string descripcion, Prioridad prioridad, DateTime fechaLimite)
    {
        if (fechaLimite == default)
            throw new DomainException("La fecha límite de la tarea es obligatoria.");
        if (fechaLimite < FechaInicio)
            throw new DomainException("La fecha límite de la tarea no puede ser anterior al inicio del proyecto.");

        Tareas.Add(new Tarea(Guid.NewGuid(), titulo, descripcion, prioridad, fechaLimite, this.Id));
    }

    // Requisito: Calcular porcentaje de avance
    public decimal CalcularPorcentajeAvance()
    {
        if (!Tareas.Any()) return 0;
        var tareasCompletadas = Tareas.Count(t => t.Estado == EstadoTarea.Completada);
        return (decimal)tareasCompletadas / Tareas.Count * 100;
    }

    // Requisito: Impedir eliminación si hay tareas pendientes
    public void ValidarParaEliminacion()
    {
        if (Tareas.Any(t => t.Estado != EstadoTarea.Completada))
            throw new DomainException("No se puede eliminar el proyecto porque tiene tareas sin completar.");
    }
}
