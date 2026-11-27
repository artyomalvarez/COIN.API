using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Application.Dtos.Proyectos;
using COIN.Application.Dtos.Tareas;
using COIN.Application.Services;
using COIN.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace COIN.Api.Controllers;

[ApiController]
[Route("api/v1/proyectos")]
public class ProyectosController : ControllerBase
{
    private readonly ProyectoService _proyectoService;
    private readonly TareaService _tareaService;

    public ProyectosController(ProyectoService proyectoService, TareaService tareaService)
    {
        _proyectoService = proyectoService;
        _tareaService = tareaService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProyectoResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProyectoResponse>> CrearProyecto([FromBody] CrearProyectoRequest request)
    {
        var resultado = await _proyectoService.CrearProyectoAsync(request);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Id }, resultado);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProyectoResponse>>> ObtenerTodos()
    {
        var resultado = await _proyectoService.ObtenerTodosAsync();
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProyectoResponse>> ObtenerPorId(Guid id)
    {
        var resultado = await _proyectoService.ObtenerPorIdAsync(id);
        return Ok(resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProyectoResponse>> Actualizar(
        Guid id,
        [FromBody] ActualizarProyectoRequest request)
    {
        var resultado = await _proyectoService.ActualizarAsync(id, request);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}/tareas")]
    public async Task<ActionResult<IEnumerable<TareaResponse>>> ObtenerTareas(
        Guid id,
        [FromQuery] EstadoTarea? estado,
        [FromQuery] Prioridad? prioridad)
    {
        var resultado = await _tareaService.ObtenerAsync(id, estado, prioridad, vencidas: false);
        return Ok(resultado);
    }

    [HttpPost("{id:guid}/tareas")]
    [ProducesResponseType(typeof(TareaResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<TareaResponse>> CrearTarea(
        Guid id,
        [FromBody] CrearTareaRequest request)
    {
        var resultado = await _tareaService.CrearAsync(id, request);
        return CreatedAtAction(
            nameof(TareasController.ObtenerPorId),
            "Tareas",
            new { id = resultado.Id },
            resultado);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        await _proyectoService.EliminarAsync(id);
        return NoContent();
    }
}
