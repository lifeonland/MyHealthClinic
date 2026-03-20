using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyHealth.Model
{
    public class Tenant
    {
        public int TenantId { get; set; }

        [NotMapped]
        public int PatientId { get; set; }

        public string Name { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string City { get; set; } = null!;

        public int WaitTimeAvg { get; set; }

        public string Creator { get; set; } = null!;

        public string AssociatedUsername { get; set; } = null!;
    }
}
