using Microsoft.AspNetCore.Mvc;
using MoratoLabs.HexagonalTasks.Api.Models.Requests;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;
using Microsoft.AspNetCore.Authorization;


namespace MoratoLabs.HexagonalTasks.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController: ControllerBase
    {
        private readonly CreateTask _createTask;
        private readonly ListTasks _listTasks;

        private readonly CompleteTask _completeTask;

        private readonly DeleteTask _deleteTask;

        public TaskController(CreateTask createTask, ListTasks listTasks, CompleteTask completeTask, DeleteTask deleteTask)
        {
            _createTask = createTask;
            _listTasks = listTasks;
            _completeTask = completeTask;
            _deleteTask = deleteTask;
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> Create(
        [FromBody] CreateTaskRequest request)
        {
            var createdTask = await _createTask.ExecuteAsync(request.Title);
            return StatusCode(201, createdTask);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TaskItem>>> GetAll(CancellationToken cancellationToken)
        {
            var tasks = await _listTasks.ExecuteAsync(cancellationToken);
            return Ok(tasks);
        }


        [HttpPut("{id:guid}/complete")]
        public async Task<ActionResult<TaskItem>> Complete(Guid id, CancellationToken cancellationToken)
        {
            var task = await _completeTask.ExecuteAsync(id, cancellationToken);

            if (task is null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _deleteTask.ExecuteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
