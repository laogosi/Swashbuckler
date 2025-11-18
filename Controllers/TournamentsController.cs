using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckler.Data;
using Swashbuckler.Models;
using System.Security.Claims;

namespace Swashbuckler.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TournamentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public TournamentsController(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public class TournamentUpdateDto
        {
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int MaxParticipants { get; set; }
        }

        public class AddParticipantDto
        {
            public int UserId { get; set; }
            public int? Seed { get; set; }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tournaments = await _context.Tournaments
                .Select(t => new
                {
                    t.Id,
                    t.Name,
                    t.Description,
                    t.StartDate,
                    t.EndDate,
                    t.MaxParticipants
                })
                .ToListAsync();

            return Ok(tournaments);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Participants).ThenInclude(p => p.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournament == null)
                return NotFound();

            var result = new
            {
                tournament.Id,
                tournament.Name,
                tournament.Description,
                tournament.StartDate,
                tournament.EndDate,
                tournament.MaxParticipants,
                Participants = tournament.Participants.Select(p => new
                {
                    p.Id,
                    UserName = p.User.UserName,
                    Email = p.User.Email
                })
            };

            return Ok(result);
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMy()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");

            var query = _context.Tournaments.AsQueryable();
            if (!isAdmin)
                query = query.Where(t => t.OrganizerId == userId);

            var data = await query
                .OrderByDescending(t => t.StartDate)
                .Select(t => new { t.Id, t.Name, t.StartDate, t.EndDate, t.MaxParticipants })
                .ToListAsync();

            return Ok(data);
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Tournament model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return Unauthorized("User not found");

            model.OrganizerId = user.Id;
            _context.Tournaments.Add(model);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TournamentUpdateDto dto)
        {
            var tournament = await _context.Tournaments.FirstOrDefaultAsync(t => t.Id == id);
            if (tournament == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");
            if (!isAdmin && tournament.OrganizerId != userId) return Forbid();

            tournament.Name = dto.Name;
            tournament.Description = dto.Description;
            tournament.StartDate = dto.StartDate;
            tournament.EndDate = dto.EndDate;
            tournament.MaxParticipants = dto.MaxParticipants;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated" });
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournament == null)
                return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");
            if (!isAdmin && tournament.OrganizerId != userId)
                return Forbid();

            // 🗑️ Видаляємо всі матчі цього турніру
            var matches = _context.Matches.Where(m => m.TournamentId == id);
            _context.Matches.RemoveRange(matches);

            // 🗑️ Видаляємо всіх учасників турніру
            _context.Participants.RemoveRange(tournament.Participants);

            // 🗑️ Видаляємо сам турнір
            _context.Tournaments.Remove(tournament);

            await _context.SaveChangesAsync();
            return Ok(new { message = "Турнір видалено." });
        }


        [Authorize(Roles = "organizer,admin")]
        [HttpPost("{id}/participants")]
        public async Task<IActionResult> AddParticipant(int id, [FromBody] AddParticipantDto dto)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tournament == null) return NotFound("Tournament not found.");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");
            if (!isAdmin && tournament.OrganizerId != userId) return Forbid();

            if (tournament.Participants.Any(p => p.UserId == dto.UserId))
                return BadRequest("User already registered.");

            if (tournament.Participants.Count >= tournament.MaxParticipants)
                return BadRequest("Tournament is full.");

            var seed = dto.Seed ?? (tournament.Participants.Count + 1);
            _context.Participants.Add(new Participant
            {
                TournamentId = id,
                UserId = dto.UserId,
                Seed = seed
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "Participant added." });
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpDelete("{id}/participants/{participantId}")]
        public async Task<IActionResult> RemoveParticipant(int id, int participantId)
        {
            var tournament = await _context.Tournaments.FirstOrDefaultAsync(t => t.Id == id);
            if (tournament == null) return NotFound("Tournament not found.");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");
            if (!isAdmin && tournament.OrganizerId != userId) return Forbid();

            var hasMatches = await _context.Matches.AnyAsync(m => m.TournamentId == id);
            if (hasMatches) return BadRequest("Cannot remove participants after bracket generation.");

            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.Id == participantId && p.TournamentId == id);
            if (participant == null) return NotFound("Participant not found.");

            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Participant removed." });
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpPost("{id}/generate-bracket")]
        public async Task<IActionResult> GenerateBracket(int id)
        {
            var tournament = await _context.Tournaments
                .Include(t => t.Participants)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournament == null)
                return NotFound("Tournament not found.");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("admin");
            if (!isAdmin && tournament.OrganizerId != userId) return Forbid();

            if (tournament.Participants.Count < 2)
                return BadRequest("Not enough participants to generate bracket.");

            var existingMatches = await _context.Matches
                .Where(m => m.TournamentId == id)
                .AnyAsync();

            if (existingMatches)
                return BadRequest("Bracket already generated.");

            var participants = tournament.Participants.OrderBy(p => p.Seed).ToList();

            if (participants.Count % 2 != 0)
            {
                var byePlayer = participants.Last();
                participants.Remove(byePlayer);

                var autoWin = new Match
                {
                    TournamentId = id,
                    PlayerAId = byePlayer.Id,
                    PlayerBId = byePlayer.Id,
                    WinnerId = byePlayer.Id,
                    ScoreA = 1,
                    ScoreB = 0,
                    RoundNumber = 0,
                    PlayedAt = DateTime.UtcNow
                };

                _context.Matches.Add(autoWin);
            }

            for (int i = 0; i < participants.Count; i += 2)
            {
                var match = new Match
                {
                    TournamentId = id,
                    PlayerAId = participants[i].Id,
                    PlayerBId = participants[i + 1].Id,
                    RoundNumber = 1
                };
                _context.Matches.Add(match);
            }

            await _context.SaveChangesAsync();

            var bracket = await _context.Matches
                .Include(m => m.PlayerA).ThenInclude(p => p.User)
                .Include(m => m.PlayerB).ThenInclude(p => p.User)
                .Where(m => m.TournamentId == id && m.RoundNumber == 1)
                .Select(m => new
                {
                    m.Id,
                    Round = m.RoundNumber,
                    PlayerA = m.PlayerA.User.UserName,
                    PlayerB = m.PlayerB.User.UserName
                })
                .ToListAsync();

            return Ok(bracket);
        }

        [AllowAnonymous]
        [HttpGet("{id}/bracket")]
        public async Task<IActionResult> GetBracket(int id)
        {
            var matches = await _context.Matches
                .Include(m => m.PlayerA).ThenInclude(p => p.User)
                .Include(m => m.PlayerB).ThenInclude(p => p.User)
                .Include(m => m.Winner).ThenInclude(p => p.User)
                .Where(m => m.TournamentId == id)
                .OrderBy(m => m.RoundNumber)
                .ToListAsync();

            if (!matches.Any())
                return NotFound("No matches found for this tournament.");

            var rounds = matches
                .GroupBy(m => m.RoundNumber)
                .Select(g => new
                {
                    Round = g.Key,
                    Matches = g.Select(m => new
                    {
                        MatchId = m.Id,
                        PlayerA = m.PlayerA?.User?.UserName ?? "TBD",
                        PlayerB = m.PlayerB?.User?.UserName ?? "TBD",
                        Winner = m.Winner?.User?.UserName,
                        ScoreA = m.ScoreA,
                        ScoreB = m.ScoreB
                    })
                });

            return Ok(rounds);
        }

        [Authorize(Roles = "organizer,admin")]
        [HttpPost("matches/{id}/result")]
        public async Task<IActionResult> ReportResult(int id, [FromBody] MatchResultDto result)
        {
            var match = await _context.Matches
                .Include(m => m.Tournament)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
                return NotFound("Match not found.");

            if (match.WinnerId != null)
                return BadRequest("Result already submitted.");

            match.ScoreA = result.ScoreA;
            match.ScoreB = result.ScoreB;

            if (result.ScoreA == result.ScoreB)
                return BadRequest("Match cannot end in a draw.");

            match.WinnerId = result.ScoreA > result.ScoreB ? match.PlayerAId : match.PlayerBId;
            match.PlayedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await GenerateNextRound(match.TournamentId, match.RoundNumber);

            return Ok(new
            {
                message = "Match result recorded.",
                matchId = match.Id,
                winnerId = match.WinnerId
            });
        }

        private async Task GenerateNextRound(int tournamentId, int currentRound)
        {
            var currentMatches = await _context.Matches
                .Where(m => m.TournamentId == tournamentId && m.RoundNumber == currentRound)
                .Include(m => m.Winner)
                .ToListAsync();

            if (currentMatches.Any(m => m.WinnerId == null))
                return; // Не всі матчі завершені — не генеруємо наступний раунд

            var winners = currentMatches
                .Select(m => m.Winner)
                .Where(w => w != null)
                .ToList();

            if (winners.Count < 2)
                return; // Турнір завершився, залишився один переможець

            var nextRound = currentRound + 1;

            for (int i = 0; i < winners.Count; i += 2)
            {
                if (i + 1 < winners.Count)
                {
                    var match = new Match
                    {
                        TournamentId = tournamentId,
                        PlayerAId = winners[i]!.Id,
                        PlayerBId = winners[i + 1]!.Id,
                        RoundNumber = nextRound
                    };
                    _context.Matches.Add(match);
                }
                else
                {
                    var bye = new Match
                    {
                        TournamentId = tournamentId,
                        PlayerAId = winners[i]!.Id,
                        PlayerBId = winners[i]!.Id,
                        WinnerId = winners[i]!.Id,
                        RoundNumber = nextRound,
                        ScoreA = 1,
                        ScoreB = 0,
                        PlayedAt = DateTime.UtcNow
                    };
                    _context.Matches.Add(bye);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
