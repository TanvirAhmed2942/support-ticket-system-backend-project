namespace TicketSystem.Domain.Entity
{
    public class UserEntity : BaseEntity
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public Guid RoleId { get; set; } = Guid.Empty;

        public List<TicketEntity?> Tickets { get; set; } = new List<TicketEntity?>();

        public UserEntity(string userName, string email, string phoneNumber, string passwordHash) : base()
        {
            UserName = userName;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
        }

        public void UpdateProfile(string userName, string email, string phoneNumber)
        {
            UserName = userName;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void UpdatePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
        }
    }
}
