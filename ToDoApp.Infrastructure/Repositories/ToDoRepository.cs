using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ToDoApp.Domain.Entities;
using ToDoApp.Domain.Interfaces;
using ToDoApp.Infrastructure.Data;

namespace ToDoApp.Infrastructure.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext _context;

        public ToDoRepository(AppDbContext context)
        {
            _context = context;
        }

        // Add a new ToDoItem (does not save changes)
        public async Task AddAsync(ToDoItem item)
        {
            await _context.ToDoItems.AddAsync(item);
        }

        // Delete an existing ToDoItem (does not save changes)
        public async Task DeleteAsync(ToDoItem item)
        {
            _context.ToDoItems.Remove(item);
        }

        // Get all ToDoItems
        public async Task<List<ToDoItem>> GetAllAsync()
        {
            return await _context.ToDoItems.ToListAsync();
        }

        // Get ToDoItem by Id
        public async Task<ToDoItem?> GetByIdAsync(int id)
        {
            return await _context.ToDoItems.FindAsync(id);
        }

        // Get all ToDoItems for a specific user
        public async Task<List<ToDoItem>> GetByUserIdAsync(string userId)
        {
            return await _context.ToDoItems
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        // Filter ToDoItems by completion status
        public async Task<List<ToDoItem>> FilterAsync(bool isComplete)
        {
            return await _context.ToDoItems
                .Where(i => i.IsCompleted == isComplete)
                .ToListAsync();
        }

        // Mark a ToDoItem as done (does not save changes)
        public async Task MarkAsDoneAsync(ToDoItem item)
        {
            item.IsCompleted = true;
            _context.ToDoItems.Update(item);
        }

        // Update an existing ToDoItem (does not save changes)
        public async Task UpdateAsync(ToDoItem item)
        {
            _context.ToDoItems.Update(item);
        }

        // Save all changes to the database
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
