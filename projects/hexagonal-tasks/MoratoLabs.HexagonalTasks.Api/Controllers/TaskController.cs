using Microsoft.AspNetCore.Mvc;
using MoratoLabs.HexagonalTasks.Api.Models.Requests;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;


namespace MoratoLabs.HexagonalTasks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController: ControllerBase
    {
        private readonly CreateTask _createTask;
        private readonly ListTasks _listTasks;

        public TaskController(CreateTask createTask, ListTasks listTasks)
        {
            _createTask = createTask;
            _listTasks = listTasks;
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

    }
}
