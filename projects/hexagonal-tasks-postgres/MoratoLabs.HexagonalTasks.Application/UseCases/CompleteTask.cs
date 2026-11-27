using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MoratoLabs.HexagonalTasks.Application.UseCases
{
    public class CompleteTask
    {
        private readonly ITaskRepository _taskRepository;

        public CompleteTask(ITaskRepository taskRrepository)
        {
            _taskRepository = taskRrepository;

        }

        public async Task<TaskItem?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = await _taskRepository.GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return null;
            }

            task.Complete();
            //await _taskRepository.SaveAsync(task, cancellationToken);
            await _taskRepository.SaveChangesAsync(cancellationToken);
            return task;
        }


    }
}
