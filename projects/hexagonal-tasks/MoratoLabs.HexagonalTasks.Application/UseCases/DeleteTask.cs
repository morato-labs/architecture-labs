using System;
using System.Threading;
using System.Threading.Tasks;
using MoratoLabs.HexagonalTasks.Application.Ports;

namespace MoratoLabs.HexagonalTasks.Application.UseCases
{
    public class DeleteTask
    {
        private readonly ITaskRepository _taskRepository;

        public DeleteTask(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _taskRepository.DeleteAsync(id, cancellationToken);
        }
    }
}
