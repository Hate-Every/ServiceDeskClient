namespace ServiceDeskClient.Models
{
    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public bool IsFinal { get; set; }
        public string Color { get; set; } = "";
        public string Description { get; set; } = "";
        public int SortOrder { get; set; }
    }
}