namespace Swashbuckler.Models
{
    public class Participant
    {
        public int Id { get; set; }
        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int Seed { get; set; }
    }
}
