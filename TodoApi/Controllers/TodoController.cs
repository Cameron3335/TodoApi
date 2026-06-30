using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(ITodoService todoService) : ControllerBase
    {

        [HttpGet("{id}")]
        public async Task<ActionResult<Todo>> GetTodoById(Guid id) 
        {
            Todo todo = null;
            try
            {
               todo =  await todoService.GetTodoById(id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(todo);
        }

        [HttpGet]
        public async Task<ActionResult<List<Todo>>> GetAllTodos()
        {
            List<Todo> todos = null;

            try
            {
                 todos = await todoService.GetAllTodos();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

            return Ok(todos);
        }

        [HttpPost]
        public async Task<ActionResult<Todo>> CreateTodo(TodoDto todo)
        {
            Todo createdTodo = null;
            try
            {
                createdTodo = await todoService.CreateTodo(todo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(createdTodo);
        }

        [HttpPut]
        public async Task<ActionResult<Todo>> UpdateTodo(Guid id, TodoDto todo)
        {
            Todo updatedTodo = null;

            try
            {
                updatedTodo = await todoService.UpdateTodo(id, todo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(updatedTodo);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteTodo(Guid id)
        {
            bool isDeleted = false;
            try
            {
                isDeleted = await todoService.DeleteTodo(id);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            return Ok(isDeleted);
        }
    }
}
