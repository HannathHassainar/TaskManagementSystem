using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Services.Interfaces;
using Microsoft.Extensions.Hosting;

namespace TaskManagement.Services.Implementation.BackgroundServices
{
    public class TaskNotificationService: BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public TaskNotificationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();

                //var pendingTasks = repository.GetAllAsync()
                //                             .Where(t => !t.IsCompleted)
                //                             .Count();
                var pendingTasks = await repository.GetAllAsync();

                //var pendingTasks = tasks.Count(t => !t.IsCompleted);

                Console.WriteLine(
                    $"[{DateTime.Now}] Pending Tasks: {pendingTasks}");

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
