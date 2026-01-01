using System;

namespace ToDoApp.Domain.Entities
{
    public class ToDoItem
    {
        public int Id { get; set; }

        // Required field for EF Core
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; } = false;

        // Automatically set creation time
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Link to the user
        public string UserId { get; set; } = string.Empty;
    }
}
