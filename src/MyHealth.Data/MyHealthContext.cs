using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore; // Provides DbSet and DbContextOptions
using MyHealth.Model; // Provides Patient, Appointment, etc.
using System;

namespace MyHealth.Data
{
    public class MyHealthContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public MyHealthContext(DbContextOptions<MyHealthContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<Doctor> Doctors { get; set; } = null!;
        public DbSet<Tenant> Tenants { get; set; } = null!;
        public DbSet<Medicine> Medicines { get; set; } = null!;
        public DbSet<HomeAppointment> HomeAppointments { get; set; } = null!;
        public DbSet<ClinicAppointment> ClinicAppointments { get; set; } = null!;
        public DbSet<Tip> Tips { get; set; } = null!;
        public DbSet<ExpensesSummary> ExpensesSummaries { get; set; } = null!;
        public DbSet<PatientsSummary> PatientsSummaries { get; set; } = null!;
        public DbSet<ClinicSummary> ClinicSummaries { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(b => { b.Property(u => u.Id).ValueGeneratedOnAdd(); });

            builder.Entity<Patient>(b =>
            {
                b.HasKey(p => p.Id);
                b.Property(p => p.Id).ValueGeneratedOnAdd().HasColumnType("int");
                b.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
                b.Property(p => p.LastName).IsRequired().HasMaxLength(100);
            });

            builder.Entity<Appointment>(b =>
            {
                b.HasKey(a => a.Id);
                b.Property(a => a.Id).ValueGeneratedOnAdd().HasColumnType("int");
                b.HasOne(a => a.Patient).WithMany(p => p.Appointments).HasForeignKey(a => a.PatientId);
                b.HasOne(a => a.Doctor).WithMany(d => d.Appointments).HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);

                b.HasDiscriminator<string>("AppointmentType")
                    .HasValue<Appointment>("Base")
                    .HasValue<HomeAppointment>("Home")
                    .HasValue<ClinicAppointment>("Clinic");

                b.HasDiscriminator<string>("AppointmentType")
                    .HasValue<Appointment>("Base")
                    .HasValue<HomeAppointment>("Home")
                    .HasValue<ClinicAppointment>("Clinic");
            });
        }
    }
}