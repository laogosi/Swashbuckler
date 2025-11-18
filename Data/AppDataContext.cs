using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Swashbuckler.Models;

namespace Swashbuckler.Data
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tournament> Tournaments => Set<Tournament>();
        public DbSet<Participant> Participants => Set<Participant>();
        public DbSet<Match> Matches => Set<Match>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // --- Tournament → Organizer (User)
            builder.Entity<Tournament>()
                .HasOne(t => t.Organizer)
                .WithMany()
                .HasForeignKey(t => t.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);
            // не каскадно, щоб не видалити турніри разом із користувачем

            // --- Participant → Tournament
            builder.Entity<Participant>()
                .HasOne(p => p.Tournament)
                .WithMany(t => t.Participants)
                .HasForeignKey(p => p.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);
            // якщо турнір видаляють — видаляються лише його учасники

            // --- Participant → User
            builder.Entity<Participant>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            // користувач не видаляється навіть якщо його запис видаляється

            // --- Match → Tournament
            builder.Entity<Match>()
                .HasOne(m => m.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(m => m.TournamentId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Match → PlayerA
            builder.Entity<Match>()
                .HasOne(m => m.PlayerA)
                .WithMany()
                .HasForeignKey(m => m.PlayerAId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Match → PlayerB
            builder.Entity<Match>()
                .HasOne(m => m.PlayerB)
                .WithMany()
                .HasForeignKey(m => m.PlayerBId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Match → Winner
            builder.Entity<Match>()
                .HasOne(m => m.Winner)
                .WithMany()
                .HasForeignKey(m => m.WinnerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
