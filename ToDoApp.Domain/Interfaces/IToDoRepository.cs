using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoApp.Domain.Entities;

namespace ToDoApp.Domain.Interfaces
{
    public interface IToDoRepository
    {
        // Get all ToDo items
        Task<List<ToDoItem>> GetAllAsync();

        // Get a ToDo item by its ID
        Task<ToDoItem?> GetByIdAsync(int id);

        // Get all ToDo items for a specific user
        Task<List<ToDoItem>> GetByUserIdAsync(string userId);

        // Add a new ToDo item
        Task AddAsync(ToDoItem item);

        // Update an existing ToDo item
        Task UpdateAsync(ToDoItem item);

        // Delete a ToDo item
        Task DeleteAsync(ToDoItem item);

        // Mark a ToDo item as done
        Task MarkAsDoneAsync(ToDoItem item);

        // Filter ToDo items by completion status
        Task<List<ToDoItem>> FilterAsync( bool isComplete);

        // Commit all changes to the database
        Task SaveChangesAsync();
    }
}
