namespace TicketSystem.Domain.Entity
{
    public class TicketEntity : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Guid CategoryId { get; set; } = Guid.Empty;
        public CategoryEntity Category { get; set; } = null!;

        public Guid UserId { get; set; } = Guid.Empty;
        public UserEntity User { get; set; } = null!;
    }
}
