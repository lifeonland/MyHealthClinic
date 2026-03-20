using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json.Converters;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHealth.Model
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        public string Name { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Mobile { get; set; } = null!;

        public string Email { get; set; } = null!;

        public byte[] Picture { get; set; } = null!;

        public bool Deleted { get; set; } 

        public int TenantId { get; set; }

        public Tenant Tenant { get; set; } = null!;

        [JsonConverter(typeof(StringEnumConverter))]
        public Specialities Speciality { get; set; }

        public int CurrentRoomNumber { get; set; }

        public int PatientCount { get; set; }

        public bool Synchronized { get; set; }

        [NotMapped]
        public ICollection<Patient> Patients { get; set; } = null!;

        public ICollection<ClinicAppointment> ClinicAppointments { get; set; } = null!;

        public ICollection<HomeAppointment> HomeAppointments { get; set; } = null!;

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();


        // This properties are needed to integrate the database with Mobile App
        public DateTimeOffset? CreatedAt { get; set; }

        public string Id { get; set; } = null!;

        public DateTimeOffset? UpdatedAt { get; set; }

        public byte[] Version { get; set; } = null!;
    }
}
