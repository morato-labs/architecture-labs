using System;
using System.Threading;
using System.Threading.Tasks;
using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Application.UseCases
{
    public class CreateTask
    {
        //injeção de dependencia
        private readonly ITaskRepository _taskRepository;
        
        public CreateTask(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;

        }

        //
        public async Task<TaskItem> ExecuteAsync(string title, CancellationToken cancellationToken = default) {

            var task = new TaskItem(title);
            //await _taskRepository.SaveAsync(task, cancellationToken);
            await _taskRepository.AddAsync(task, cancellationToken);
            await _taskRepository.SaveChangesAsync(cancellationToken);
            return task;

            throw new NotImplementedException();

        }
    }
}
