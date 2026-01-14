using Microsoft.EntityFrameworkCore;
using VehicleInfoHub.Api.Models;

namespace VehicleInfoHub.Api.Data
{
    public class VehicleInfoHubContext : DbContext
    {
        public VehicleInfoHubContext(DbContextOptions<VehicleInfoHubContext> options) : base(options)
        {
        }

        public DbSet<VehicleAssignment> VehicleAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure the VehicleAssignment entity
            modelBuilder.Entity<VehicleAssignment>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.VehicleNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Terminal)
                    .HasMaxLength(50);

                entity.Property(e => e.LocationNumber)
                    .HasMaxLength(50);

                entity.Property(e => e.FobNumber)
                    .HasMaxLength(50);

                entity.Property(e => e.DataKey)
                    .HasMaxLength(50);

                entity.Property(e => e.SealNumber)
                    .HasMaxLength(50);

                entity.Property(e => e.AssignedByName)
                    .HasMaxLength(100);

                entity.Property(e => e.AssignedByPNumber)
                    .HasMaxLength(20);

                entity.Property(e => e.DateAssigned)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.DateUpdated)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.IsDeleted)
                    .IsRequired()
                    .HasDefaultValue(false);

                // Create indexes for better performance
                entity.HasIndex(e => e.VehicleNumber)
                    .HasDatabaseName("IX_VehicleAssignments_VehicleNumber");

                entity.HasIndex(e => e.Terminal)
                    .HasDatabaseName("IX_VehicleAssignments_Terminal");

                entity.HasIndex(e => e.IsDeleted)
                    .HasDatabaseName("IX_VehicleAssignments_IsDeleted");
            });
        }
    }
}
