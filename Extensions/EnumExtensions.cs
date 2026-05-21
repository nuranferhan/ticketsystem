using TicketSystem.Enums;

namespace TicketSystem.Extensions
{
    public static class EnumExtensions
    {
        public static string ToDisplayString(this TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Open => "Acik",
                TicketStatus.InProgress => "Islemde",
                TicketStatus.Resolved => "Cozuldu",
                TicketStatus.Closed => "Kapandi",
                _ => status.ToString()
            };
        }

        public static string ToBadgeClass(this TicketStatus status)
        {
            return status switch
            {
                TicketStatus.Open => "badge-open",
                TicketStatus.InProgress => "badge-progress",
                TicketStatus.Resolved => "badge-resolved",
                TicketStatus.Closed => "badge-closed",
                _ => "badge-secondary"
            };
        }

        public static string ToDisplayString(this TicketPriority priority)
        {
            return priority switch
            {
                TicketPriority.Low => "Dusuk",
                TicketPriority.Medium => "Orta",
                TicketPriority.High => "Yuksek",
                TicketPriority.Critical => "Kritik",
                _ => priority.ToString()
            };
        }

        public static string ToPriorityClass(this TicketPriority priority)
        {
            return priority switch
            {
                TicketPriority.Low => "priority-low",
                TicketPriority.Medium => "priority-medium",
                TicketPriority.High => "priority-high",
                TicketPriority.Critical => "priority-critical",
                _ => ""
            };
        }

        public static string ToDisplayString(this TicketCategory category)
        {
            return category switch
            {
                TicketCategory.Technical => "Teknik",
                TicketCategory.Billing => "Faturalama",
                TicketCategory.General => "Genel",
                TicketCategory.Feature => "Ozellik Istegi",
                TicketCategory.Bug => "Hata Bildirimi",
                _ => category.ToString()
            };
        }
    }
}
