using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Domain.DTO;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.Models;
using TaskManagement.Services.Interfaces;

namespace TaskManagement.Services.Implementation
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ToDoTaskDTO> AddTask(ToDoTaskDTO taskDTO)
        {
            try
            {
                var ItemFromFrontEnd = new ToDoTask
                {
                    ToDoTaskId = taskDTO.ToDoTaskId,
                    TaskName = taskDTO.TaskName,
                    TaskDescription = taskDTO.TaskDescription,
                    CreatedDate = taskDTO.CreatedDate,
                    DueDate = taskDTO.DueDate,
                    Status = taskDTO.Status,
                    AssignedTo = taskDTO.AssignedTo,
                    CompletedDate = taskDTO.CompletedDate
                };
                var AddedTask = await _unitOfWork.TaskRepo.AddAsync(ItemFromFrontEnd);
                await _unitOfWork.SaveChangesAsync();

                var ItemToFrontEnd = new ToDoTaskDTO
                {
                    ToDoTaskId = AddedTask.ToDoTaskId,
                    TaskName = AddedTask.TaskName,
                    TaskDescription = AddedTask.TaskDescription,
                    CreatedDate = AddedTask.CreatedDate,
                    DueDate = AddedTask.DueDate,
                    Status = AddedTask.Status,
                    AssignedTo = AddedTask.AssignedTo,
                    CompletedDate = AddedTask.CompletedDate
                };
                return ItemToFrontEnd;
            }
            catch (Exception ex)
            {
                return taskDTO;
            }
        }

        public async Task<ToDoTaskDTO> DeleteTask(int id)
        {
            var ItemToBeDeleted = await _unitOfWork.TaskRepo.GetAsync(id);
            if (ItemToBeDeleted == null)
                return null;
            else
            {
                var deletedItem = _unitOfWork.TaskRepo.Remove(ItemToBeDeleted);
                await _unitOfWork.SaveChangesAsync();

                var ItemToFrontEnd = new ToDoTaskDTO
                {
                    ToDoTaskId = deletedItem.ToDoTaskId,
                    TaskName = deletedItem.TaskName,
                    TaskDescription = deletedItem.TaskDescription,
                    CreatedDate = deletedItem.CreatedDate,
                    DueDate = deletedItem.DueDate,
                    Status = deletedItem.Status,
                    AssignedTo = deletedItem.AssignedTo,
                    CompletedDate = deletedItem.CompletedDate
                };
                return ItemToFrontEnd;
            }
        }

        public async Task<IEnumerable<ToDoTaskDTO>> GetAllTasks()
        {
            var list = await _unitOfWork.TaskRepo.GetAllAsync();

            var userDtoList = list.Select(x => new ToDoTaskDTO
            {
                ToDoTaskId = x.ToDoTaskId,
                TaskName = x.TaskName,
                TaskDescription = x.TaskDescription,
                CreatedDate = x.CreatedDate,
                DueDate = x.DueDate,
                Status = x.Status,
                AssignedTo = x.AssignedTo,
                CompletedDate = x.CompletedDate
            });
            return userDtoList;
        }

        public async Task<ToDoTaskDTO> GetByTaskId(int id)
        {
            var item = await _unitOfWork.TaskRepo.GetAsync(id);
            if (item == null)
                return null;
            else
            {
                var ItemToFrontEnd = new ToDoTaskDTO
                {
                    ToDoTaskId = item.ToDoTaskId,
                    TaskName = item.TaskName,
                    TaskDescription = item.TaskDescription,
                    CreatedDate = item.CreatedDate,
                    DueDate = item.DueDate,
                    Status = item.Status,
                    AssignedTo = item.AssignedTo,
                    CompletedDate = item.CompletedDate
                };
                return ItemToFrontEnd;
            }
        }

        public async Task<ToDoTaskDTO> UpdateTask(int id, ToDoTaskDTO taskDTO)
        {
            var itemToBeUpdated = await _unitOfWork.TaskRepo.GetAsync(id);
            if (itemToBeUpdated == null)
                return null;
            else
            {
                itemToBeUpdated.ToDoTaskId = taskDTO.ToDoTaskId;
                itemToBeUpdated.TaskName = taskDTO.TaskName;
                itemToBeUpdated.TaskDescription = taskDTO.TaskDescription;
                itemToBeUpdated.CreatedDate = taskDTO.CreatedDate;
                itemToBeUpdated.DueDate = taskDTO.DueDate;
                itemToBeUpdated.Status = taskDTO.Status;
                itemToBeUpdated.AssignedTo = taskDTO.AssignedTo;
                itemToBeUpdated.CompletedDate = taskDTO.CompletedDate;

                var UpdatedItem = _unitOfWork.TaskRepo.Edit(itemToBeUpdated);
                await _unitOfWork.SaveChangesAsync();

                var ItemToFrontEnd = new ToDoTaskDTO
                {
                    ToDoTaskId = UpdatedItem.ToDoTaskId,
                    TaskName = UpdatedItem.TaskName,
                    TaskDescription = UpdatedItem.TaskDescription,
                    CreatedDate = UpdatedItem.CreatedDate,
                    DueDate = UpdatedItem.DueDate,
                    Status = UpdatedItem.Status,
                    AssignedTo = UpdatedItem.AssignedTo,
                    CompletedDate = UpdatedItem.CompletedDate
                };
                return ItemToFrontEnd;
            }
        }
    }
}
