using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicFlow.Entities.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public DateTime AppointmentDate { get; set; }

        public string Description { get; set; } = string.Empty;

        public AppointmentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
