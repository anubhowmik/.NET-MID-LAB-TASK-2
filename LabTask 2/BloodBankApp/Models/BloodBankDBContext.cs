using Microsoft.EntityFrameworkCore;

namespace BloodBankApp.Models
{
    // This mirrors the DbContext produced by:
    // dotnet ef dbcontext scaffold "Server=...;Database=BloodBankDB;..." Microsoft.EntityFrameworkCore.SqlServer -o Models
    public class BloodBankDBContext : DbContext
    {
        public BloodBankDBContext(DbContextOptions<BloodBankDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Donor> Donors { get; set; }
        public virtual DbSet<Donation> Donations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Donor>(entity =>
            {
                entity.ToTable("Donor");
                entity.HasKey(d => d.DonorId);
            });

            modelBuilder.Entity<Donation>(entity =>
            {
                entity.ToTable("Donation");
                entity.HasKey(d => d.DonationId);

                entity.HasOne(d => d.Donor)
                      .WithMany(p => p.Donations)
                      .HasForeignKey(d => d.DonorId)
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("FK_Donation_Donor");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
