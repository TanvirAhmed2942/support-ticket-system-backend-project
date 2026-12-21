namespace TicketSystem.Domain.Entity
{
    public class RatingFeedbackEntity
    {
        public int Rating { get; set; } = 0;
        public string Feedback { get; set; } = string.Empty;

        public Guid TicketId { get; set; } = Guid.Empty;


        public RatingFeedbackEntity(int rating, string feedback, Guid ticketId) : base()
        {
            Rating = rating;
            Feedback = feedback;
            TicketId = ticketId;
        }
    }
}