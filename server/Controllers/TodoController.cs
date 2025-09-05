using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using csharp_refresh_project.Data;
using csharp_refresh_project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using TodoApi.Models;

namespace csharp_refresh_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TodoService _todoService;

        public TodoController(AppDbContext context, TodoService todoService)
        {
            _context = context;
            _todoService = todoService;
        }

        [HttpPost]
        public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoItem)
        {
            var createdItem = await _todoService.CreateTodoItemAsync(todoItem);

            if (createdItem == null)
            {
                return BadRequest();
            }

            return CreatedAtAction(nameof(GetTodoItem), new { id = createdItem.Id }, todoItem);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetTodoItem(long id)
        {
            var todoItem = await _todoService.GetTodoItemAsync(id);

            if (todoItem == null)
            {
                return NotFound();
            }

            return todoItem;
        }

        [HttpGet]
        public async Task<ActionResult<List<TodoItem>>> GetTodoItems()
        {
            var todoItems = await _todoService.GetTodoItemsAsync();
            return todoItems;
        }

        [HttpPut]
        public async Task<ActionResult<TodoItem?>> UpdateTodoItem(TodoItem item)
        {
            var updatedItem = await _todoService.UpdateTodoItemAsync(item);

            if (updatedItem == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTodoItem(long id)
        {
            var operation = await _todoService.DeleteTodoItemAsync(id);

            if (operation == false)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}