namespace TicketSystem.Domain.Entity
{
    public class TicketConversation : BaseEntity
    {

        public string Message { get; set; } = string.Empty;
        public Guid CreatedBy { get; set; }
        public DateTime LastConversation { get; set; } = DateTime.UtcNow;
        public Guid TicketId { get; set; } = Guid.Empty;
        public TicketEntity Ticket { get; set; } = null!;
        public List<UserEntity> Users { get; set; } = new List<UserEntity>();
    }

}
