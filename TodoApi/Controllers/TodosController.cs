using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private static readonly List<Todo> _todos = new();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_todos);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Todo todo)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                return BadRequest(new { message = "Title cannot be empty." });
            }

            todo.Id = Guid.NewGuid();
            _todos.Add(todo);

            return Created($"/api/todos/{todo.Id}", todo);
        }

        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] Todo updatedTodo)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(updatedTodo.Title))
            {
                return BadRequest(new { message = "Title cannot be empty." });
            }

            todo.Title = updatedTodo.Title;
            todo.Completed = updatedTodo.Completed;

            return Ok(todo);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }

            _todos.Remove(todo);
            return NoContent();
        }
    }
}
