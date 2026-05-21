using Microsoft.AspNetCore.Identity;

namespace TicketSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Department { get; set; }

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
    }
}
