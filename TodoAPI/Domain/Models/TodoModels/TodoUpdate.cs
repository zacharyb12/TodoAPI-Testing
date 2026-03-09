using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Domain.Models.TodoModels
{
    public class TodoUpdate
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool isComplete { get; set; }

    }
}
