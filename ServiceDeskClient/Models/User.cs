namespace ServiceDeskClient.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }
}