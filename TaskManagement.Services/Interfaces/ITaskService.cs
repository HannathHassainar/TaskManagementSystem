using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.DTO;

namespace TaskManagement.Services.Interfaces
{
    public interface ITaskService
    {
        public Task<IEnumerable<ToDoTaskDTO>> GetAllTasks();
        public Task<ToDoTaskDTO> GetByTaskId(int id);
        public Task<ToDoTaskDTO> AddTask(ToDoTaskDTO taskDTO);
        public Task<ToDoTaskDTO> UpdateTask(int id, ToDoTaskDTO taskDTO);
        public Task<ToDoTaskDTO> DeleteTask(int id);
    }
}
