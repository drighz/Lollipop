namespace Lollipop.DAL.Entities
{
    public class UserProfile
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public ICollection<Interest> Interests { get; set; } = new List<Interest>();
    }
}
