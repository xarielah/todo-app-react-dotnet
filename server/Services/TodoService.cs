using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using csharp_refresh_project.Repositories;
using TodoApi.Models;

namespace csharp_refresh_project.Services
{
    public class TodoService : ITodoService
    {
        private readonly TodoRepository _repository;

        public TodoService(TodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<TodoItem?> GetTodoItemAsync(long id)
        {
            var item = await _repository.Get(id);
            return item;
        }

        public async Task<List<TodoItem>> GetTodoItemsAsync(/** Implement filters, limit, skip here */)
        {
            var itemsList = await _repository.GetAll();
            return itemsList;
        }

        public async Task<TodoItem?> UpdateTodoItemAsync(TodoItem item)
        {
            var updatedItem = await _repository.Put(item);
            return updatedItem;
        }

        public async Task<bool> DeleteTodoItemAsync(long id)
        {
            return await _repository.Delete(id);
        }

        public async Task<TodoItem?> CreateTodoItemAsync(TodoItem item)
        {
            var createdItem = await _repository.Add(item);
            return createdItem;
        }
    }
}