using ToDoApp.Application.DTOs;
using ToDoApp.Application.Interfaces;
using ToDoApp.Domain.Entities;
using ToDoApp.Domain.Interfaces;

namespace ToDoApp.Application.Services
{
    public class ToDoServices : IToDoServices
    {
        private readonly IToDoRepository _repository;
        private readonly IUserContext _userContext;

        public ToDoServices(IToDoRepository repository, IUserContext userContext)
        {
            _repository = repository;
            _userContext = userContext;
        }

        public async Task<ToDoItem> AddAsync(ToDoCreateDto dto)
        {
            var userId = _userContext.GetUserId();

            var item = new ToDoItem
            {
                Title = dto.Title,
                IsCompleted = false,
                UserId = userId
            };

            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            return item;
        }

        public async Task DeleteAsync(int id)
        {
            var userId = _userContext.GetUserId();
            var item = await _repository.GetByIdAsync(id);

            if (item == null || item.UserId != userId)
                throw new Exception("Not found or unauthorized");

            await _repository.DeleteAsync(item);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<ToDoItem>> GetAllAsync()
        {
            var userId = _userContext.GetUserId();
            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task<ToDoItem?> GetByIdAsync(int id)
        {
            var userId = _userContext.GetUserId();
            var item = await _repository.GetByIdAsync(id);

            if (item == null || item.UserId != userId)
                return null;

            return item;
        }

        public async Task UpdateAsync(int id, ToDoCreateDto dto)
        {
            var userId = _userContext.GetUserId();
            var item = await _repository.GetByIdAsync(id);

            if (item == null || item.UserId != userId)
                throw new Exception("Not found or unauthorized");

            item.Title = dto.Title;
            await _repository.UpdateAsync(item);
            await _repository.SaveChangesAsync();
        }

        public async Task MarkAsDoneAsync(int id)
        {
            var userId = _userContext.GetUserId();
            var item = await _repository.GetByIdAsync(id);

            if (item == null || item.UserId != userId)
                throw new Exception("Not found or unauthorized");

            item.IsCompleted = true;
            await _repository.UpdateAsync(item);
            await _repository.SaveChangesAsync();
        }

        public async Task<List<ToDoItem>> FilterAsync(bool isComplete)
        {
            var userId = _userContext.GetUserId();
            var items = await _repository.FilterAsync(isComplete); // only pass isComplete
            return items.FindAll(i => i.UserId == userId); // filter by current user
        }

    }
}
