using InterviewAtlas.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InterviewAtlas.Infrastructure.Data;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<ClientUnit> ClientUnits => Set<ClientUnit>();
    public DbSet<InterviewLog> InterviewLogs => Set<InterviewLog>();
    public DbSet<InterviewQuestion> InterviewQuestions => Set<InterviewQuestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>(b =>
        {
            b.ToTable("Clients");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.Name).IsRequired();
            b.HasIndex(x => x.Name).IsUnique();

            b.HasMany(x => x.Units)
                .WithOne(x => x.Client)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasMany(x => x.InterviewLogs)
                .WithOne(x => x.Client)
                .HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ClientUnit>(b =>
        {
            b.ToTable("ClientUnits");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.HasIndex(x => new { x.ClientId, x.TeamName, x.PositionName }).IsUnique();

            b.HasMany(x => x.InterviewLogs)
                .WithOne(x => x.ClientUnit)
                .HasForeignKey(x => x.ClientUnitId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InterviewLog>(b =>
        {
            b.ToTable("InterviewLogs");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.Property(x => x.CreatedByUserId).IsRequired();

            // Date-only (no time zone) semantics
            b.Property(x => x.InterviewDate)
                .IsRequired()
                .HasColumnType("date");

            b.Property(x => x.IsInterviewerAnonymous).HasDefaultValue(true);

            b.HasIndex(x => new { x.ClientId, x.ClientUnitId, x.InterviewDate });

            b.HasMany(x => x.Questions)
                .WithOne(x => x.InterviewLog)
                .HasForeignKey(x => x.InterviewLogId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InterviewQuestion>(b =>
        {
            b.ToTable("InterviewQuestions");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.Property(x => x.QuestionText).IsRequired();

            b.HasIndex(x => x.InterviewLogId);
        });
    }
}