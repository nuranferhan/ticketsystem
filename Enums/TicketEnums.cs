namespace TicketSystem.Enums
{
    public enum TicketStatus
    {
        Open = 0,
        InProgress = 1,
        Resolved = 2,
        Closed = 3
    }

    public enum TicketPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }

    public enum TicketCategory
    {
        Technical = 0,
        Billing = 1,
        General = 2,
        Feature = 3,
        Bug = 4
    }
}
