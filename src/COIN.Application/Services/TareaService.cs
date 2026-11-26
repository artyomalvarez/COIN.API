using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using COIN.Application.Common.Exceptions;
using COIN.Application.Dtos.Tareas;
using COIN.Application.Interfaces;
using COIN.Domain.Entities;
using COIN.Domain.Exceptions;

namespace COIN.Application.Services;

public class TareaService
{
    private readonly ITareaRepository _tareaRepository;
    private readonly IProyectoRepository _proyectoRepository;

    public TareaService(ITareaRepository tareaRepository, IProyectoRepository proyectoRepository)
    {
        _tareaRepository = tareaRepository;
        _proyectoRepository = proyectoRepository;
    }

    public async Task<TareaResponse> CrearAsync(Guid proyectoId, CrearTareaRequest request)
    {
        var proyecto = await _proyectoRepository.ObtenerPorIdAsync(proyectoId);
        if (proyecto is null)
            throw new NotFoundException("Proyecto", proyectoId);

        proyecto.AgregarTarea(request.Titulo, request.Descripcion, request.Prioridad, request.FechaLimite);
        var tarea = proyecto.Tareas.Last();
        await _tareaRepository.AgregarAsync(tarea);

        return ToResponse(tarea);
    }

    public async Task<IReadOnlyList<TareaResponse>> ObtenerAsync(
        Guid? proyectoId,
        EstadoTarea? estado,
        Prioridad? prioridad,
        bool vencidas)
    {
        if (estado.HasValue && !Enum.IsDefined(estado.Value))
            throw new DomainException("El estado indicado no es válido.");
        if (prioridad.HasValue && !Enum.IsDefined(prioridad.Value))
            throw new DomainException("La prioridad indicada no es válida.");

        if (proyectoId.HasValue && !await _proyectoRepository.ExisteAsync(proyectoId.Value))
            throw new NotFoundException("Proyecto", proyectoId.Value);

        var tareas = await _tareaRepository.ObtenerAsync(proyectoId, estado, prioridad, vencidas);
        return tareas.Select(ToResponse).ToList();
    }

    public async Task<TareaResponse> ObtenerPorIdAsync(Guid id)
    {
        var tarea = await ObtenerTareaOrFailAsync(id);
        return ToResponse(tarea);
    }

    public async Task<TareaResponse> ActualizarAsync(Guid id, ActualizarTareaRequest request)
    {
        var tarea = await ObtenerTareaOrFailAsync(id);
        var proyecto = await _proyectoRepository.ObtenerPorIdAsync(tarea.ProyectoId);
        if (proyecto is null)
            throw new NotFoundException("Proyecto", tarea.ProyectoId);
        if (request.FechaLimite < proyecto.FechaInicio)
            throw new DomainException(
                "La fecha límite de la tarea no puede ser anterior al inicio del proyecto.");

        tarea.Actualizar(request.Titulo, request.Descripcion, request.Prioridad, request.FechaLimite);
        await _tareaRepository.ActualizarAsync(tarea);
        return ToResponse(tarea);
    }

    public async Task<TareaResponse> CambiarEstadoAsync(Guid id, CambiarEstadoTareaRequest request)
    {
        var tarea = await ObtenerTareaOrFailAsync(id);
        tarea.CambiarEstado(request.Estado);
        await _tareaRepository.ActualizarAsync(tarea);
        return ToResponse(tarea);
    }

    public async Task EliminarAsync(Guid id)
    {
        var tarea = await ObtenerTareaOrFailAsync(id);
        await _tareaRepository.EliminarAsync(tarea);
    }

    private async Task<Tarea> ObtenerTareaOrFailAsync(Guid id)
    {
        var tarea = await _tareaRepository.ObtenerPorIdAsync(id);
        return tarea ?? throw new NotFoundException("Tarea", id);
    }

    private static TareaResponse ToResponse(Tarea tarea) =>
        new(tarea.Id, tarea.ProyectoId, tarea.Titulo, tarea.Descripcion, tarea.Estado, tarea.Prioridad,
            tarea.FechaLimite);
}
