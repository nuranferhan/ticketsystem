using System.ComponentModel.DataAnnotations;
using TicketSystem.Enums;
using TicketSystem.Models;

namespace TicketSystem.ViewModels
{
    // ---- Auth ViewModels ----

    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Sifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatirla")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ad Soyad 2-100 karakter arasinda olmalidir.")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Gecerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Departman")]
        public string? Department { get; set; }

        [Required(ErrorMessage = "Sifre zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Sifre en az 6 karakter olmalidir.")]
        [DataType(DataType.Password)]
        [Display(Name = "Sifre")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sifre tekrari zorunludur.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Sifreler eslesmiyor.")]
        [Display(Name = "Sifre Tekrari")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    // ---- Ticket ViewModels ----

    public class CreateTicketViewModel
    {
        [Required(ErrorMessage = "Baslik zorunludur.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Baslik 5-200 karakter arasinda olmalidir.")]
        [Display(Name = "Baslik")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aciklama zorunludur.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Aciklama en az 10 karakter olmalidir.")]
        [Display(Name = "Aciklama")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Oncelik")]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Display(Name = "Kategori")]
        public TicketCategory Category { get; set; } = TicketCategory.Technical;
    }

    public class TicketDetailViewModel
    {
        public Ticket Ticket { get; set; } = null!;
        public List<TicketReply> Replies { get; set; } = new();
        public AddReplyViewModel ReplyForm { get; set; } = new();
        public bool IsAgent { get; set; }
        public bool IsAdmin { get; set; }
        public List<ApplicationUser> AvailableAgents { get; set; } = new();
    }

    public class AddReplyViewModel
    {
        [Required(ErrorMessage = "Mesaj zorunludur.")]
        [StringLength(3000, MinimumLength = 2, ErrorMessage = "Mesaj en az 2 karakter olmalidir.")]
        [Display(Name = "Mesajiniz")]
        public string Message { get; set; } = string.Empty;

        public int TicketId { get; set; }
    }

    public class TicketListViewModel
    {
        public List<Ticket> Tickets { get; set; } = new();
        public TicketStatus? FilterStatus { get; set; }
        public TicketPriority? FilterPriority { get; set; }
        public TicketCategory? FilterCategory { get; set; }
        public string? SearchTerm { get; set; }
        public int TotalCount { get; set; }
        public int OpenCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int ClosedCount { get; set; }
    }

    // ---- Admin ViewModels ----

    public class AdminDashboardViewModel
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int TotalUsers { get; set; }
        public int TotalAgents { get; set; }
        public List<Ticket> RecentTickets { get; set; } = new();
        public List<Ticket> CriticalTickets { get; set; } = new();
    }

    public class AssignAgentViewModel
    {
        public int TicketId { get; set; }
        public string AgentId { get; set; } = string.Empty;
    }

    public class UpdateStatusViewModel
    {
        public int TicketId { get; set; }
        public TicketStatus Status { get; set; }
    }

    // ---- Layout ViewModel ----

    public class LayoutViewModel
    {
        public string UserFullName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public int OpenTicketCount { get; set; }
    }
}
