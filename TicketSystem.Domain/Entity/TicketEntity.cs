using TicketSystem.Domain.Enums;

namespace TicketSystem.Domain.Entity
{
    public class TicketEntity : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;


        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public TicketPriority Priority { get; set; } = TicketPriority.Low;
        public bool IsResolved { get; set; } = false;

        // Ticket Timestamps
        public DateTime? InProgressAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        // Category Relationship
        public Guid CategoryId { get; set; }
        public CategoryEntity Category { get; set; } = null!;

        // Ticket Owner Relationship
        public Guid UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        // Ticket Resolver Relationship
        public Guid? ResolvedBy { get; set; }
        public UserEntity? Resolver { get; set; }


        // Conversations Relationship
        public ICollection<TicketConversation> Conversations { get; set; }
            = new List<TicketConversation>();


        public TicketEntity(string title, string description, TicketPriority priority, Guid categoryId, Guid userId)
            : base()
        {
            Title = title;
            Description = description;
            Priority = priority;
            CategoryId = categoryId;
            UserId = userId;
        }


        public void UpdateTicket(string title, string description)
        {
            Title = title;
            Description = description;

        }

        public void UpdateStatus(TicketStatus status)
        {
            Status = status;
            if (status == TicketStatus.InProgress)
            {
                InProgressAt = DateTime.UtcNow;
            }
            else if (status == TicketStatus.Resolved)
            {
                ResolvedAt = DateTime.UtcNow;
                IsResolved = true;
            }
            else if (status == TicketStatus.Closed)
            {
                ClosedAt = DateTime.UtcNow;
            }
        }

        public void AssignResolver(Guid resolverId)
        {
            ResolvedBy = resolverId;
        }

        public void UpdatePriority(TicketPriority priority)
        {
            Priority = priority;
        }

        public void UpdateCategory(Guid categoryId)
        {
            CategoryId = categoryId;
        }
    }
}