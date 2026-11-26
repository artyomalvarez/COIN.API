using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Domain.Entities;

namespace COIN.Application.Interfaces;

public interface IProyectoRepository
{
    Task<Proyecto?> ObtenerPorIdAsync(Guid id);
    Task<IEnumerable<Proyecto>> ObtenerTodosAsync();
    Task AgregarAsync(Proyecto proyecto);
    Task ActualizarAsync(Proyecto proyecto);
    Task EliminarAsync(Proyecto proyecto);
    Task<bool> ExisteAsync(Guid id);
}
