namespace TodoAPI.Domain.Models.TodoModels
{
    public class TodoCreate
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool isComplete { get; set; }

        public Guid UserId { get; set; }
    }
}
