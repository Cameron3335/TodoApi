using TodoApi.Models;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        Task<Todo> CreateTodo(TodoDto todo);

        Task<Todo> UpdateTodo(Guid id, TodoDto todo);

        Task<bool> DeleteTodo(Guid Id);

        Task<List<Todo>> GetAllTodos();

        Task<Todo> GetTodoById(Guid id);
    }
}
