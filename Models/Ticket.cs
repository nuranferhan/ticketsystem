using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TicketSystem.Enums;

namespace TicketSystem.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Baslik zorunludur.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Baslik 5 ile 200 karakter arasinda olmalidir.")]
        [Display(Name = "Baslik")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aciklama zorunludur.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Aciklama en az 10 karakter olmalidir.")]
        [Display(Name = "Aciklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Durum")]
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        [Display(Name = "Oncelik")]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Display(Name = "Kategori")]
        public TicketCategory Category { get; set; } = TicketCategory.Technical;

        [Display(Name = "Olusturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Guncelleme Tarihi")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Kapanma Tarihi")]
        public DateTime? ClosedAt { get; set; }

        [ForeignKey("Customer")]
        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        [ForeignKey("AssignedAgent")]
        public string? AssignedAgentId { get; set; }
        public ApplicationUser? AssignedAgent { get; set; }

        public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
    }
}
