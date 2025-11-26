using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.API.Data;
using Todo.API.Models;

namespace Todo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {

        private AppDbContext _context = new AppDbContext(); // contexto do banco de dados
        [HttpGet]
        public List<TodoModel> GetTodos()
        {
            return _context.Todos.ToList(); // traz todo mundo
        }

        [HttpPost]
        public ActionResult AddTodo([FromBody] TodoModel todo) // ActionResult retorna o código (ex: 404, 204, 200, 201 etc.)
        {

            _context.Todos.Add(todo);
            _context.SaveChanges(); // commit 
            return Created();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteTodo(Guid id)
        {

            var todo = _context.Todos.Find(id);

            if (todo == null)
            {
                return NotFound();
            }

            _context.Todos.Remove(todo);
            _context.SaveChanges();
            return NoContent();
        }


        [HttpPut("{id}")]
        public TodoModel UpdateTodo(Guid id)
        {

            var todo = _context.Todos.Find(id);
            if (todo is null)
            {
                return null;
            }
            todo.IsCompleted = !todo.IsCompleted;
            _context.Todos.Update(todo);
            _context.SaveChanges();
            return todo;
        }

        [HttpGet("{id}")]
        public TodoModel GetOne(Guid id)
        {

            var todo = _context.Todos.Find(id);
            if (todo is null)
            {
                return null;
            }
            return todo;
        }
    }
}
