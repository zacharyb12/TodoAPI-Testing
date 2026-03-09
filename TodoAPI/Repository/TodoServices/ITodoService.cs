using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Repository.TodoServices
{
    public interface ITodoService
    {
        IEnumerable<Todo> GetAllTodos(Guid id);
        Todo? GetTodoById(Guid id);
        Todo AddTodo(TodoCreate todo);
        bool DeleteTodo(Guid id);
        bool UpdateTodo(TodoUpdate todo,Guid id,Guid userId);
    }
}
