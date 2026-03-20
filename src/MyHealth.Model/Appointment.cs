using System;
using System.ComponentModel.DataAnnotations;

namespace MyHealth.Model
{
    public abstract class Appointment
    {
        [Key]
        public int Id { get; set; }
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public DateTime DateTime { get; set; }

        public string Description { get; set; } = null!;

        public Specialities Speciality { get; set; }

        public bool IsUrgent { get; set; }

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

    }
}
