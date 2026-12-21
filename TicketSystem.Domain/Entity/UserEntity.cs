namespace TicketSystem.Domain.Entity
{
    public class UserEntity : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<TicketEntity> Tickets { get; set; } = new List<TicketEntity>();
    }
}
