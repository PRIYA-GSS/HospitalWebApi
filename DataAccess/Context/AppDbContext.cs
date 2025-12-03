using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;

namespace DataAccess.Context
{
    public class AppDbContext:IdentityDbContext<IdentityUser,IdentityRole>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Doctor>()
                .HasOne(doc => doc.Department)
                .WithMany(d => d.Doctors)
                .HasForeignKey(doc => doc.DepartmentId);
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.AppUser)
                .WithOne(a => a.Patient)
                .HasForeignKey(p => p.UserId);
            modelBuilder.Entity<Appointment>
            .HasOne(a => a.Doctor)
            .WithMany(doc=>doc.Appointments)
            .HasForeignKey(a => a.DoctorId);
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Appointments)
                .WithOne(a => a.Patient);
            modelBuilder.Entity<Appointment>()
                .Property(a => a.Fee)
                .HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Department>
                .HasIndex(d => d.Code).IsUnique();
            modelBuilder.Entity<Doctor>
                .HasIndex(doc => doc.Email).IsUnique();
            modelBuilder.Entity<Patient>
                .HasIndex(p => p.Email).IsUnique();

        }
            
    }
}
