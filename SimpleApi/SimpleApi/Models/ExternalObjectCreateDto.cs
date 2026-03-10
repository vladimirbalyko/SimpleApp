namespace SimpleApi.Models
{
    public class ExternalObjectCreateDto
    {
        public string Name { get; set; } = default!;
        public Dictionary<string, object> Data { get; set; } = new();
    }
}
