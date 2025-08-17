using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApi_WithFrontEnd.Models;

namespace TodoApi_WithFrontEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> items = new()
        {
            new TodoItem { Id = 1, Name = "Sample Task", IsComplete = false }
        };

        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> Get() => items;

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem item)
        {
            item.Id = items.Count + 1;
            items.Add(item);
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoItem updated)
        {
            var item = items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();

            item.Name = updated.Name;
            item.IsComplete = updated.IsComplete;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();

            items.Remove(item);
            return NoContent();
        }
    }
}
