using TicketSystem.Domain.Enums;

namespace TicketSystem.Domain.Entity
{
    public class NotificationEntity : BaseEntity
    {
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; } = NotificationType.Info;



        public NotificationEntity(string message, NotificationType type, bool isRead = false) : base()
        {
            Message = message;
            Type = type;
            IsRead = isRead;
        }
    }
}