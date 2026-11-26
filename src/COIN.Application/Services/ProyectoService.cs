using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Application.Common.Exceptions;
using COIN.Application.Dtos.Proyectos;
using COIN.Application.Interfaces;
using COIN.Domain.Entities;

namespace COIN.Application.Services;

public class ProyectoService
{
    private readonly IProyectoRepository _repository;

    public ProyectoService(IProyectoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProyectoResponse> CrearProyectoAsync(CrearProyectoRequest request)
    {
        var proyecto = new Proyecto(Guid.NewGuid(), request.Nombre, request.Descripcion, request.FechaInicio, request.FechaFin);

        if (request.Tareas != null)
        {
            foreach (var t in request.Tareas)
            {
                proyecto.AgregarTarea(t.Titulo, t.Descripcion, t.Prioridad, t.FechaLimite);
            }
        }

        await _repository.AgregarAsync(proyecto);

        return ToResponse(proyecto);
    }

    public async Task<IEnumerable<ProyectoResponse>> ObtenerTodosAsync()
    {
        var proyectos = await _repository.ObtenerTodosAsync();
        var lista = new List<ProyectoResponse>();
        foreach (var p in proyectos)
        {
            lista.Add(ToResponse(p));
        }
        return lista;
    }

    public async Task<ProyectoResponse> ObtenerPorIdAsync(Guid id)
    {
        var proyecto = await _repository.ObtenerPorIdAsync(id);
        if (proyecto == null)
            throw new NotFoundException("Proyecto", id);

        return ToResponse(proyecto);
    }

    public async Task<ProyectoResponse> ActualizarAsync(Guid id, ActualizarProyectoRequest request)
    {
        var proyecto = await _repository.ObtenerPorIdAsync(id);
        if (proyecto == null)
            throw new NotFoundException("Proyecto", id);

        proyecto.Actualizar(request.Nombre, request.Descripcion, request.FechaInicio, request.FechaFin);
        await _repository.ActualizarAsync(proyecto);

        return ToResponse(proyecto);
    }

    public async Task EliminarAsync(Guid id)
    {
        var proyecto = await _repository.ObtenerPorIdAsync(id);
        if (proyecto == null)
            throw new NotFoundException("Proyecto", id);

        // Requisito: Impedir eliminación si hay tareas pendientes o en progreso
        proyecto.ValidarParaEliminacion();

        await _repository.EliminarAsync(proyecto);
    }

    private static ProyectoResponse ToResponse(Proyecto proyecto) =>
        new(proyecto.Id, proyecto.Nombre, proyecto.Descripcion, proyecto.FechaInicio, proyecto.FechaFin,
            proyecto.CalcularPorcentajeAvance());
}
