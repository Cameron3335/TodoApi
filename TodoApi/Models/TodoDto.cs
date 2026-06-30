using TodoApi.Enums;

namespace TodoApi.Models
{
    public class TodoDto
    {
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Status Status { get; set; }

    }
}
