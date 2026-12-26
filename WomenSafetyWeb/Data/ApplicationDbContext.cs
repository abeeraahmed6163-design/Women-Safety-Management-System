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

        // Admin tables
        public DbSet<HelperApplication> HelperApplications { get; set; }
        
        public DbSet<Report> Reports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User and Emergency Contacts
            modelBuilder.Entity<EmergencyContact>()
                .HasOne(e => e.User)
                .WithMany(u => u.EmergencyContacts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User and Email Verification
            modelBuilder.Entity<EmailVerification>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Help Requests and Seeker
            modelBuilder.Entity<HelpRequest>()
                .HasOne(r => r.Seeker)
                .WithMany(u => u.RequestsAsSeeker)
                .HasForeignKey(r => r.SeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Help Requests and Helper
            modelBuilder.Entity<HelpRequest>()
                .HasOne(r => r.Helper)
                .WithMany(u => u.RequestsAsHelper)
                .HasForeignKey(r => r.HelperId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelpRequest>()
                .HasIndex(r => r.Status);

            // Request Updates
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

            // Feedback and Help Request
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Request)
                .WithOne(r => r.Feedback)
                .HasForeignKey<Feedback>(f => f.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Feedback sender
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.FromUser)
                .WithMany(u => u.FeedbackGiven)
                .HasForeignKey(f => f.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Feedback receiver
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

            // Helper Applications and Users
            modelBuilder.Entity<HelperApplication>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HelperApplication>()
                .HasIndex(a => a.Status)
                .HasDatabaseName("IX_HelperApplications_Status");

            // Reports and Users
            modelBuilder.Entity<Report>()
                .HasOne(r => r.Reporter)
                .WithMany()
                .HasForeignKey(r => r.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.ReportedUser)
                .WithMany()
                .HasForeignKey(r => r.ReportedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasIndex(r => r.Status)
                .HasDatabaseName("IX_Reports_Status");

            modelBuilder.Entity<Report>()
                .HasIndex(r => r.ReporterId)
                .HasDatabaseName("IX_Reports_ReporterId");

            modelBuilder.Entity<Report>()
                .HasIndex(r => r.ReportedUserId)
                .HasDatabaseName("IX_Reports_ReportedUserId");
        }
    }
}

