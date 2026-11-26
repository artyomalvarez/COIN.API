using System;
using COIN.Domain.Exceptions;

namespace COIN.Domain.Entities;

public class Tarea
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public EstadoTarea Estado { get; private set; }
    public Prioridad Prioridad { get; private set; }
    public DateTime FechaLimite { get; private set; }
    
    public Guid ProyectoId { get; private set; }

    private Tarea() { } // Para EF Core

    public Tarea(Guid id, string titulo, string descripcion, Prioridad prioridad, DateTime fechaLimite, Guid proyectoId)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("El título de la tarea es obligatorio.");
        if (descripcion is null)
            throw new DomainException("La descripción de la tarea es obligatoria.");
        if (!Enum.IsDefined(prioridad))
            throw new DomainException("La prioridad indicada no es válida.");
        if (fechaLimite == default)
            throw new DomainException("La fecha límite de la tarea es obligatoria.");

        Id = id;
        Titulo = titulo;
        Descripcion = descripcion;
        Prioridad = prioridad;
        FechaLimite = fechaLimite;
        ProyectoId = proyectoId;
        Estado = EstadoTarea.Pendiente; // Inicia pendiente
    }

    // Requisito: Cambiar estado
    public void CambiarEstado(EstadoTarea nuevoEstado)
    {
        if (!Enum.IsDefined(nuevoEstado))
            throw new DomainException("El estado indicado no es válido.");

        Estado = nuevoEstado;
    }

    // Requisito: Consultar vencidas no completadas
    public bool EstaVencida()
    {
        return FechaLimite < DateTime.UtcNow && Estado != EstadoTarea.Completada;
    }

    public void Actualizar(string titulo, string descripcion, Prioridad prioridad, DateTime fechaLimite)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("El título de la tarea es obligatorio.");
        if (descripcion is null)
            throw new DomainException("La descripción de la tarea es obligatoria.");
        if (!Enum.IsDefined(prioridad))
            throw new DomainException("La prioridad indicada no es válida.");
        if (fechaLimite == default)
            throw new DomainException("La fecha límite de la tarea es obligatoria.");

        Titulo = titulo;
        Descripcion = descripcion;
        Prioridad = prioridad;
        FechaLimite = fechaLimite;
    }
}
