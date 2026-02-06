using Microsoft.EntityFrameworkCore;
using SupportTickets.Api.Models;

namespace SupportTickets.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<TicketStatusHistory> TicketStatusHistories => Set<TicketStatusHistory>();
        public DbSet<TicketComment> TicketComments => Set<TicketComment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique username
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Unique ticket number
            modelBuilder.Entity<Ticket>()
                .HasIndex(t => t.TicketNumber)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                    .HasOne(t => t.AssignedToAdmin)
                    .WithMany(u => u.AssignedTickets)
                    .HasForeignKey(t => t.AssignedToAdminId)
                    .OnDelete(DeleteBehavior.SetNull);


            // Ticket -> CreatedByUser
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedByUser)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);


                 modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedByUser)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket -> AssignedToAdmin (optional)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedToAdmin)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AssignedToAdminId)
                .OnDelete(DeleteBehavior.SetNull);

            // StatusHistory -> Ticket
            modelBuilder.Entity<TicketStatusHistory>()
                .HasOne(h => h.Ticket)
                .WithMany(t => t.StatusHistory)
                .HasForeignKey(h => h.TicketId);

            // StatusHistory -> ChangedByUser
            modelBuilder.Entity<TicketStatusHistory>()
                .HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comments -> Ticket
            modelBuilder.Entity<TicketComment>()
                .HasOne(c => c.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TicketId);

            // Comments -> CommentedByUser
            modelBuilder.Entity<TicketComment>()
                .HasOne(c => c.CommentedByUser)
                .WithMany()
                .HasForeignKey(c => c.CommentedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}