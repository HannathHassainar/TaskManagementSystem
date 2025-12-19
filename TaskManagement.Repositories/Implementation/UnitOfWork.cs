using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Repositories.Data;

namespace TaskManagement.Repositories.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskContext _context;
        public ITaskRepository TaskRepo  { get; private set; }

        public UnitOfWork(TaskContext context)
        {
            _context = context;
            TaskRepo = new TaskRepository(_context);

        }
        public async Task<int> SaveChangesAsync()
        {
            int rowsaffected = await _context.SaveChangesAsync();
            return rowsaffected;
        }
    }
}
