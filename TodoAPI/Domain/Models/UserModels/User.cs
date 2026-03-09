using TodoAPI.Domain.Models.TodoModels;

namespace TodoAPI.Domain.Models.UserModels
{
    public class User
    {
        public Guid Id { get; set; }

        public string PasswordHash { get; set; }

        public string Email { get; set; }

        public string Role { get; set; }

        public IEnumerable<Todo> Todos { get; set; }


    }
}
