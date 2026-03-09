using TodoAPI.Domain.Data;
using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Repository.TodoServices
{
    public class TodoService(TodoContext _context) : ITodoService
    {

        public IEnumerable<Todo> GetAllTodos(Guid id)
        {
            return _context.Todos.Where(t => t.UserId == id).ToList();
        }

        public Todo? GetTodoById(Guid id)
        {
            Todo? t = _context.Todos.FirstOrDefault(t => t.Id == id);

            if(t == null)
            {
                return null;
            }

            return t;
        }

        public Todo AddTodo(TodoCreate todo)
        {
            Todo t = new Todo()
            {
                Id = Guid.NewGuid(),
                Name = todo.Name,
                Description = todo.Description,
                isComplete = todo.isComplete,
                UserId = todo.UserId
            };

            _context.Todos.Add(t);
            _context.SaveChanges();
            return t;
        }

        public bool DeleteTodo(Guid id) {
            Todo? todoToDelete = _context.Todos.FirstOrDefault(t => t.Id == id);
            if (todoToDelete == null)
            {
                return false;
            }
                _context.Todos.Remove(todoToDelete);
                _context.SaveChanges();
            return true;
        }

        public bool UpdateTodo(TodoUpdate todo,Guid id, Guid userId)
        {
            Todo? t = _context.Todos.FirstOrDefault(t => t.Id == id);

            if (t == null)
            {
                return false;
            }
            if(t.UserId != userId)
            {
                return false;
            }
                t.Name = todo.Name;
                t.Description = todo.Description;
                t.isComplete = todo.isComplete;
                _context.SaveChanges();

                return true;
        }
    }
}
