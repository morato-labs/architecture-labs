using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace MoratoLabs.HexagonalTasks.Application.UseCases
{
    public class ListTasks
    {
        private readonly ITaskRepository _taskRepository;

        public ListTasks(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IReadOnlyList<TaskItem>> ExecuteAsync(CancellationToken cancellationToken = default)
        {
            return await _taskRepository.GetAllAsync(cancellationToken);
        }
    }
}
