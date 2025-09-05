using TodoApi.Models;

namespace csharp_refresh_project.Services
{
    public interface ITodoService
    {
        public Task<TodoItem?> CreateTodoItemAsync(TodoItem item);
        public Task<bool> DeleteTodoItemAsync(long id);
        public Task<TodoItem?> UpdateTodoItemAsync(TodoItem item);
        public Task<List<TodoItem>> GetTodoItemsAsync(/** Implement filters, limit, skip here */);
        public Task<TodoItem?> GetTodoItemAsync(long id);
    }
}