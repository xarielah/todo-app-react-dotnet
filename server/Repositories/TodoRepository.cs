using System.Threading.Tasks;
using csharp_refresh_project.Data;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace csharp_refresh_project.Repositories
{
    public class TodoRepository
    {
        private readonly AppDbContext _context;

        public TodoRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<TodoItem?> Get(long id)
        {
            return _context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TodoItem?> Add(TodoItem item)
        {
            _context.TodoItems.Add(item);

            var addedCount = await _context.SaveChangesAsync();

            if (addedCount == 0)
            {
                return null;
            }

            return item;
        }

        public Task<List<TodoItem>> GetAll(/** Add limit, skip, filters here*/)
        {
            return _context.Set<TodoItem>().ToListAsync();
        }

        public async Task<bool> Delete(long id)
        {
            var item = await Get(id);

            if (item == null)
            {
                return false;
            }

            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TodoItem?> Put(TodoItem item)
        {
            var record = await Get(item.Id);

            if (record == null)
            {
                return null;
            }

            record.Name = item.Name;
            record.IsComplete = item.IsComplete;

            _context.TodoItems.Update(record);

            await _context.SaveChangesAsync();

            return record;
        }
    }
}