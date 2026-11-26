using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using COIN.Application.Dtos.Tareas;

namespace COIN.Application.Dtos.Proyectos;

public record CrearProyectoRequest(
    [param: Required, StringLength(200, MinimumLength = 1)] string Nombre,
    [param: Required] string Descripcion,
    DateTime FechaInicio,
    DateTime FechaFin,
    List<CrearTareaRequest>? Tareas);

public record ActualizarProyectoRequest(
    [param: Required, StringLength(200, MinimumLength = 1)] string Nombre,
    [param: Required] string Descripcion,
    DateTime FechaInicio,
    DateTime FechaFin);

public record ProyectoResponse(
    Guid Id,
    string Nombre,
    string Descripcion,
    DateTime FechaInicio,
    DateTime FechaFin,
    decimal PorcentajeAvance);
