using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.Application.DTOs;
using ToDoApp.Application.Interfaces;

namespace ToDoApp.Api.Controllers
{
    [Authorize] // Require authentication for all endpoints
    [ApiController]
    [Route("api/todo")] // Explicit route to avoid Swagger confusion
    public class ToDoController : ControllerBase
    {
        private readonly IToDoServices _services;

        public ToDoController(IToDoServices services)
        {
            _services = services;
        }

        // GET: api/todo
        // Get all ToDo items for the authenticated user
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _services.GetAllAsync();
            return Ok(list);
        }

        // GET: api/todo/{id}
        // Get a specific ToDo item by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var toDo = await _services.GetByIdAsync(id);
            if (toDo == null)
                return NotFound();

            return Ok(toDo);
        }

        // POST: api/todo
        // Create a new ToDo item
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ToDoCreateDto dto)
        {
            var createdItem = await _services.AddAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdItem.Id },
                createdItem
            );
        }

        // PUT: api/todo/{id}
        // Update an existing ToDo item
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ToDoCreateDto dto)
        {
            await _services.UpdateAsync(id, dto);
            return NoContent();
        }

        // DELETE: api/todo/{id}
        // Delete a ToDo item
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _services.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/todo/{id}/done
        // Mark a ToDo item as completed
        [HttpPut("{id:int}/done")]
        public async Task<IActionResult> MarkAsDone(int id)
        {
            await _services.MarkAsDoneAsync(id);
            return Ok(new { message = "Task marked as done" });
        }

        // GET: api/todo/filter?isComplete=true
        // Filter ToDo items by completion status
        [HttpGet("filter")]
        public async Task<IActionResult> Filter([FromQuery] bool isComplete)
        {
            var result = await _services.FilterAsync(isComplete);
            return Ok(result);
        }
    }
}
