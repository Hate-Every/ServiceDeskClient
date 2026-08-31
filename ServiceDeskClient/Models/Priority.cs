namespace ServiceDeskClient.Models
{
    public class Priority
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public string Color { get; set; } = "";
        public string Description { get; set; } = "";
    }
}