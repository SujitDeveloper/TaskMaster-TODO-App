using Microsoft.EntityFrameworkCore;
using ResignationAPI.Models;

namespace ResignationAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ResignationRequest> ResignationRequests { get; set; }
        public DbSet<ResignationApproval> ResignationApprovals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ResignationRequest>()
                .HasIndex(r => r.EmployeeId);

            modelBuilder.Entity<ResignationRequest>()
                .HasIndex(r => r.Status);

            modelBuilder.Entity<ResignationRequest>()
                .HasIndex(r => r.RequestDate)
                .IsDescending();

            modelBuilder.Entity<ResignationRequest>()
                .Property(r => r.Status)
                .HasDefaultValue(WorkflowStatuses.PendingManager);

            modelBuilder.Entity<ResignationApproval>()
                .HasIndex(a => a.ResignationRequestId);

            modelBuilder.Entity<ResignationApproval>()
                .HasOne(a => a.ResignationRequest)
                .WithMany()
                .HasForeignKey(a => a.ResignationRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 