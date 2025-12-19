using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.Models;
using TaskManagement.Repositories.Data;

namespace TaskManagement.Repositories.Implementation
{
    public class TaskRepository: Repository<ToDoTask>, ITaskRepository
    {
        public TaskRepository(TaskContext context) : base(context)
        {
                
        }
    }
}
