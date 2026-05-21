using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models
{
    public class TicketReply
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Cevap icerik zorunludur.")]
        [StringLength(3000, MinimumLength = 2, ErrorMessage = "Cevap en az 2 karakter olmalidir.")]
        [Display(Name = "Mesaj")]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Olusturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsAgentReply { get; set; } = false;

        [ForeignKey("Ticket")]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        [ForeignKey("Author")]
        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser Author { get; set; } = null!;
    }
}
