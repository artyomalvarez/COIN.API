using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using COIN.Application.Interfaces;
using COIN.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace COIN.Infrastructure.Persistence.Repositories;

public class TareaRepository : ITareaRepository
{
    private readonly ApplicationDbContext _context;

    public TareaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AgregarAsync(Tarea tarea)
    {
        await _context.Tareas.AddAsync(tarea);
        await _context.SaveChangesAsync();
    }

    public Task<Tarea?> ObtenerPorIdAsync(Guid id)
    {
        return _context.Tareas.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IReadOnlyList<Tarea>> ObtenerAsync(
        Guid? proyectoId,
        EstadoTarea? estado,
        Prioridad? prioridad,
        bool vencidas)
    {
        var query = _context.Tareas.AsNoTracking().AsQueryable();

        if (proyectoId.HasValue)
            query = query.Where(t => t.ProyectoId == proyectoId.Value);
        if (estado.HasValue)
            query = query.Where(t => t.Estado == estado.Value);
        if (prioridad.HasValue)
            query = query.Where(t => t.Prioridad == prioridad.Value);
        if (vencidas)
        {
            var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
            query = query.Where(t => t.FechaLimite < now && t.Estado != EstadoTarea.Completada);
        }

        return await query.OrderBy(t => t.FechaLimite).ToListAsync();
    }

    public async Task ActualizarAsync(Tarea tarea)
    {
        _context.Tareas.Update(tarea);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Tarea tarea)
    {
        _context.Tareas.Remove(tarea);
        await _context.SaveChangesAsync();
    }
}
