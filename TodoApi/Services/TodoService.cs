using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService(TodoContext context) : ITodoService
    {

        public async Task<Todo> CreateTodo(TodoDto todo)
        {
            Todo newTodo = new Todo();
            newTodo.Id = Guid.NewGuid();
            newTodo.Title = todo.Title;
            newTodo.Description = todo.Description;
            newTodo.CreatedDate = DateTime.UtcNow;

            context.Add(newTodo);
            await context.SaveChangesAsync();

            return newTodo;
        }

        public async Task<bool> DeleteTodo(Guid id)
        {
            Todo? todo = await context.Todos.FindAsync(id);

            if (todo == null)
            {
                throw new ArgumentException("Todo not found!");
            }

            context.Remove(todo);
            await context.SaveChangesAsync();
            return true;

        }

        public async Task<List<Todo>> GetAllTodos()
        {
            return await context.Todos.ToListAsync();
        }

        public async Task<Todo> GetTodoById(Guid id)
        {
            Todo? todo = await context.Todos.FindAsync(id);

            if(todo == null)
            {
                throw new ArgumentException("Todo not found!");
            }

            return todo;
        }

        public async Task<Todo> UpdateTodo(Guid id, TodoDto todo)
        {
            Todo? todoToUpdate = await context.Todos.FindAsync(id);

            if (todoToUpdate == null)
            {
                throw new ArgumentException("Todo not found!");
            }

            todoToUpdate.Title = todo.Title;
            todoToUpdate.Description = todo.Description;
            todoToUpdate.Status = todo.Status;

            await context.SaveChangesAsync();
            return todoToUpdate;
        }
    }
}
