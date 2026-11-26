using System;
using System.ComponentModel.DataAnnotations;
using COIN.Domain.Entities;

namespace COIN.Application.Dtos.Tareas;

public record CrearTareaRequest(
    [param: Required, StringLength(200, MinimumLength = 1)] string Titulo,
    [param: Required] string Descripcion,
    Prioridad Prioridad,
    DateTime FechaLimite);

public record ActualizarTareaRequest(
    [param: Required, StringLength(200, MinimumLength = 1)] string Titulo,
    [param: Required] string Descripcion,
    Prioridad Prioridad,
    DateTime FechaLimite);

public record CambiarEstadoTareaRequest(EstadoTarea Estado);

public record TareaResponse(
    Guid Id,
    Guid ProyectoId,
    string Titulo,
    string Descripcion,
    EstadoTarea Estado,
    Prioridad Prioridad,
    DateTime FechaLimite);
