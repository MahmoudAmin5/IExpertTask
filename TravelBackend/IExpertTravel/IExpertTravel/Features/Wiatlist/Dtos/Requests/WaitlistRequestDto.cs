namespace IExpertTravel.Features.Wiatlist.Dtos.Requests
{
    public class WaitlistRequestDto
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Destination { get; set; }
        public int GroupSize { get; set; }
    }
}
