using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHealth.Model
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string ClinicId { get; set; } = null!;

        public Gender Gender { get; set; } 

        public double Weight { get; set; }

        public double Height { get; set; }

        public string BloodType { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string Email { get; set; } = null!;

        public int Age { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Phone { get; set; } = null!;

        public byte[] Picture { get; set; } = null!;

        public bool Deleted { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        [NotMapped]
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

        public ICollection<ClinicAppointment> ClinicAppointment { get; set; } = new List<ClinicAppointment>();

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();

        public ICollection<HomeAppointment> HomeAppointments { get; set; } = new List<HomeAppointment>();

        // This properties are needed to integrate the database with Mobile App
        public DateTimeOffset? CreatedAt { get; set; }

        public string Id { get; set; } = null!;

        public DateTimeOffset? UpdatedAt { get; set; }

        public byte[] Version { get; set; } = null!;
    }
}
