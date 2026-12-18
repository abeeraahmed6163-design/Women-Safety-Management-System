
using Microsoft.EntityFrameworkCore;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<EmergencyContact> EmergencyContacts { get; set; }

        public DbSet<EmailVerification> EmailVerifications { get; set; }

        public DbSet<HelpRequest> HelpRequests { get; set; }

        public DbSet<RequestUpdate> RequestUpdates { get; set; }

        public DbSet<Feedback> Feedback { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User and Emergency Contacts relationship
            modelBuilder.Entity<EmergencyContact>()
                .HasOne(e => e.User)
                .WithMany(u => u.EmergencyContacts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User and Email Verification relationship
            modelBuilder.Entity<EmailVerification>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique email addresses
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<HelpRequest>()
                .HasOne(r => r.Seeker)
                .WithMany(u => u.RequestsAsSeeker)
                .HasForeignKey(r => r.SeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelpRequest>()
                .HasOne(r => r.Helper)
                .WithMany(u => u.RequestsAsHelper)
                .HasForeignKey(r => r.HelperId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelpRequest>()
                .HasIndex(r => r.Status);

            modelBuilder.Entity<RequestUpdate>()
                .HasOne(u => u.Request)
                .WithMany(r => r.Updates)
                .HasForeignKey(u => u.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RequestUpdate>()
                .HasOne(u => u.Helper)
                .WithMany(u => u.RequestUpdates)
                .HasForeignKey(u => u.HelperId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestUpdate>()
                .HasIndex(u => new { u.RequestId, u.CreatedAt })
                .HasDatabaseName("IX_RequestUpdates_RequestId_CreatedAt");

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Request)
                .WithOne(r => r.Feedback)
                .HasForeignKey<Feedback>(f => f.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.FromUser)
                .WithMany(u => u.FeedbackGiven)
                .HasForeignKey(f => f.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.ToUser)
                .WithMany(u => u.FeedbackReceived)
                .HasForeignKey(f => f.ToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Feedback>()
                .HasIndex(f => f.RequestId)
                .IsUnique()
                .HasDatabaseName("UX_Feedback_RequestId")
                .HasFilter("[RequestId] IS NOT NULL");

            modelBuilder.Entity<Feedback>()
                .HasIndex(f => f.ToUserId);

            modelBuilder.Entity<Feedback>()
                .ToTable(table => table.HasCheckConstraint(
                    "CK_Feedback_Rating",
                    "Rating BETWEEN 1 AND 5"));
        }
    }
}

