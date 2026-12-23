using ClubAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClubAPI.Data;

public class ClubsDbContext(DbContextOptions<ClubsDbContext> options) : IdentityDbContext<AppUser>(options){
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Club)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.ClubId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}