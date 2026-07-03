namespace Domain.Todos
{
    public class Todo
    {
        public Guid id { get; set; }

        public string Title { get; set; } = default;

        public bool IsCompluted { get; set; } = false;
    }
}
