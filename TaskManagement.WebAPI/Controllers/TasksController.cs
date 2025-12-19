using Microsoft.AspNetCore.Mvc;
using TaskManagement.Domain.DTO;
using TaskManagement.Services.Interfaces;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaskManagement.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        // GET: api/<TasksController>
        [HttpGet]
        public async Task<IEnumerable<ToDoTaskDTO>> Get()
        {
            var list = await _taskService.GetAllTasks();
            return list;
        }

        // GET api/<TasksController>/5
        [HttpGet("{id}")]
        public async Task<ToDoTaskDTO> Get(int id)
        {
            var item = await _taskService.GetByTaskId(id);
            return item;
        }

        // POST api/<TasksController>
        [HttpPost]
        public async Task<ToDoTaskDTO> Post([FromBody] ToDoTaskDTO taskDTO)
        {
            var item = await _taskService.AddTask(taskDTO);
            return item;
        }

        // PUT api/<TasksController>/5
        [HttpPut("{id}")]
        public async Task<ToDoTaskDTO> Put(int id, [FromBody] ToDoTaskDTO taskDTO)
        {
            var item = await _taskService.UpdateTask(id, taskDTO);
            return item;
        }

        // DELETE api/<TasksController>/5
        [HttpDelete("{id}")]
        public async Task<ToDoTaskDTO> Delete(int id)
        {
            var item = await _taskService.DeleteTask(id);
            return item;
        }
    }
}
