namespace IExpertTravel.Domain.Entities
{
    public class WaitlistEntry
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Destination { get; set; }
        public int GroupSize { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
