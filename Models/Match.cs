using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Swashbuckler.Models
{
    public class Match
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }

        [ForeignKey(nameof(TournamentId))]
        public Tournament Tournament { get; set; } = null!;

        // --- Гравці ---
        public int PlayerAId { get; set; }
        [ForeignKey(nameof(PlayerAId))]
        public Participant PlayerA { get; set; } = null!;

        public int PlayerBId { get; set; }
        [ForeignKey(nameof(PlayerBId))]
        public Participant PlayerB { get; set; } = null!;

        // --- Переможець ---
        public int? WinnerId { get; set; }
        [ForeignKey(nameof(WinnerId))]
        public Participant? Winner { get; set; }

        // --- Результати ---
        public int ScoreA { get; set; }
        public int ScoreB { get; set; }

        // Наприклад, для сітки турніру:
        public int RoundNumber { get; set; }
        public DateTime? PlayedAt { get; set; }
    }
}
