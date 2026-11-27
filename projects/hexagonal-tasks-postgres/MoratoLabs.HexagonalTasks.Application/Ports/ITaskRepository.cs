using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

using MoratoLabs.HexagonalTasks.Domain.Entities;


namespace MoratoLabs.HexagonalTasks.Application.Ports
{
    //interface declarada com um contrato SalveAsync que deverá ser implementado
    //nas operações específicas onde for usado
    //assim há o desacoplamento, que significa que qualquer espeficidade é tratada
    //fora daqui.
    public interface ITaskRepository
    {
        //Task SaveAsync(TaskItem task, CancellationToken cancellationToken = default);

        Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }

    
}
