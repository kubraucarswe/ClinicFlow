using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicFlow.Entities.Entities
{
    public class Doctor
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string LicenseNumber { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public Department Department { get; set; } =null!;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<DoctorSchedule> Schedules { get; set; }
    = new List<DoctorSchedule>(); 
        public ICollection<MedicalRecord> MedicalRecords { get; set; }
    = new List<MedicalRecord>();
    }
    
}
