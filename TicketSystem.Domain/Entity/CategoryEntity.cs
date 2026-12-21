namespace TicketSystem.Domain.Entity
{
    public class CategoryEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<TicketEntity> Tickets { get; set; } = new List<TicketEntity>();
    }
}
