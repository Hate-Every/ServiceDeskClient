using System;

namespace ServiceDeskClient.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int AuthorId { get; set; }          // ⬅️ ДОЛЖНО БЫТЬ!
        public int? ExecutorId { get; set; }
        public int? ApproverId { get; set; }

        public string PriorityName { get; set; }
        public string StatusName { get; set; }
        public string AuthorName { get; set; }
        public string ExecutorName { get; set; }
    }
}