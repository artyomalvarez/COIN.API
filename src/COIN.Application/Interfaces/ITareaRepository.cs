using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using COIN.Domain.Entities;

namespace COIN.Application.Interfaces;

public interface ITareaRepository
{
    Task AgregarAsync(Tarea tarea);
    Task<Tarea?> ObtenerPorIdAsync(Guid id);
    Task<IReadOnlyList<Tarea>> ObtenerAsync(
        Guid? proyectoId,
        EstadoTarea? estado,
        Prioridad? prioridad,
        bool vencidas);
    Task ActualizarAsync(Tarea tarea);
    Task EliminarAsync(Tarea tarea);
}
