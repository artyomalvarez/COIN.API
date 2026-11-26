using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Application.Dtos.Tareas;
using COIN.Application.Services;
using COIN.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace COIN.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly TareaService _tareaService;

    public TareasController(TareaService tareaService)
    {
        _tareaService = tareaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TareaResponse>>> Obtener(
        [FromQuery] Guid? proyectoId,
        [FromQuery] EstadoTarea? estado,
        [FromQuery] Prioridad? prioridad)
    {
        var tareas = await _tareaService.ObtenerAsync(proyectoId, estado, prioridad, vencidas: false);
        return Ok(tareas);
    }

    [HttpGet("vencidas")]
    public async Task<ActionResult<IEnumerable<TareaResponse>>> ObtenerVencidas()
    {
        var tareas = await _tareaService.ObtenerAsync(null, null, null, vencidas: true);
        return Ok(tareas);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TareaResponse>> ObtenerPorId(Guid id)
    {
        var tarea = await _tareaService.ObtenerPorIdAsync(id);
        return Ok(tarea);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TareaResponse>> Actualizar(
        Guid id,
        [FromBody] ActualizarTareaRequest request)
    {
        var tarea = await _tareaService.ActualizarAsync(id, request);
        return Ok(tarea);
    }

    [HttpPut("{id:guid}/estado")]
    public async Task<ActionResult<TareaResponse>> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoTareaRequest request)
    {
        var tarea = await _tareaService.CambiarEstadoAsync(id, request);
        return Ok(tarea);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        await _tareaService.EliminarAsync(id);
        return NoContent();
    }
}
