using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Swashbuckler.Models
{
    public enum TournamentFormat
    {
        SingleElimination,
        RoundRobin
    }

    public class Tournament
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TournamentFormat Format { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int MaxParticipants { get; set; }

        public int OrganizerId { get; set; }

        [ForeignKey(nameof(OrganizerId))]
        public User? Organizer { get; set; }

        public List<Participant> Participants { get; set; } = new();
        public List<Match> Matches { get; set; } = new();
    }


}
