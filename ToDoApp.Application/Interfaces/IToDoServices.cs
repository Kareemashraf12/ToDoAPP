using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Application.DTOs;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Application.Interfaces
{
    public interface IToDoServices
    {
        Task<List<ToDoItem>> GetAllAsync();
        Task<ToDoItem> GetByIdAsync(int id);
        Task<ToDoItem> AddAsync(ToDoCreateDto dto); 
        Task DeleteAsync(int id );
        Task UpdateAsync(int id, ToDoCreateDto dto);
        Task MarkAsDoneAsync(int id);
        Task<List<ToDoItem>> FilterAsync(bool isComplete);
    }
}
