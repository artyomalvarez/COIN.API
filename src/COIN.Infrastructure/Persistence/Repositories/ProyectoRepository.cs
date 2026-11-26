using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Application.Interfaces;
using COIN.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace COIN.Infrastructure.Persistence.Repositories;

public class ProyectoRepository : IProyectoRepository
{
    private readonly ApplicationDbContext _context;

    public ProyectoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Proyecto?> ObtenerPorIdAsync(Guid id)
    {
        return await _context.Proyectos
            .Include(p => p.Tareas)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Proyecto>> ObtenerTodosAsync()
    {
        return await _context.Proyectos
            .AsNoTracking()
            .Include(p => p.Tareas)
            .ToListAsync();
    }

    public async Task AgregarAsync(Proyecto proyecto)
    {
        await _context.Proyectos.AddAsync(proyecto);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Proyecto proyecto)
    {
        _context.Proyectos.Update(proyecto);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Proyecto proyecto)
    {
        _context.Proyectos.Remove(proyecto);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExisteAsync(Guid id)
    {
        return await _context.Proyectos.AnyAsync(p => p.Id == id);
    }
}
