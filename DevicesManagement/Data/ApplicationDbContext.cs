using DevicesManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Device> Devices => Set<Device>();

        public virtual DbSet<DeviceAppUser> DeviceAppUsers =>
            Set<DeviceAppUser>();

        public virtual DbSet<DeviceCategory> DeviceCategories =>
            Set<DeviceCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureDevice(modelBuilder);
            ConfigureDeviceAppUser(modelBuilder);
            ConfigureDeviceCategory(modelBuilder);

            OnModelCreatingPartial(modelBuilder);
        }

        private static void ConfigureDevice(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Device>(entity =>
            {
                entity.HasKey(device => device.Id);

                entity.HasOne(device => device.DeviceCategory)
                    .WithMany(category => category.Devices)
                    .HasForeignKey(device => device.DeviceCategoryId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName(
                        "FK_Devices_DeviceCategories");
            });
        }

        private static void ConfigureDeviceAppUser(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeviceAppUser>(entity =>
            {
                entity.HasKey(deviceAppUser => deviceAppUser.Id);
            });
        }

        private static void ConfigureDeviceCategory(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeviceCategory>(entity =>
            {
                entity.HasKey(category => category.Id);
            });
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}