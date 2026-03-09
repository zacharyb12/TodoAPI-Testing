using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Domain.Models.TodoModels
{
    public class Todo
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool isComplete { get; set; }

        public Guid UserId { get; set; }

        public User user { get; set; }

    }
}
