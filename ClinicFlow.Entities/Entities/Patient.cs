using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicFlow.Entities.Entities
{
    public class Patient
    {
        public int Id { get; set; }

        public string IdentityNumber { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; }
    = new List<MedicalRecord>();
    }
}
