namespace TicketSystem.Domain.Entity
{
    public class CategoryEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<TicketEntity> Tickets { get; set; } = new List<TicketEntity>();


        public CategoryEntity(string name) : base()
        {
            Name = name;
        }

        public void UpdateCategory(string name)
        {
            Name = name;
        }
    }
}
