using ClinicFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.DataAccess.Context
{
    public class ClinicFlowDbContext : DbContext
    {
        public ClinicFlowDbContext(DbContextOptions<ClinicFlowDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
    }
}