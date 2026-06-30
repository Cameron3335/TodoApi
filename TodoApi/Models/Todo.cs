using TodoApi.Enums;

namespace TodoApi.Models
{
    public class Todo
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Status Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? CompleteDate { get; set; }
    }
}
