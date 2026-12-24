using ClinicFlow.DataAccess.Context;
using ClinicFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.DataAccess.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ClinicFlowDbContext _context;

        public AppointmentRepository(ClinicFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .AsNoTracking()
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAsync(Appointment appointment)
        {
            appointment.CreatedAt = DateTime.Now;

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Appointment appointment)
        {
            var existingAppointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == appointment.Id);

            if (existingAppointment == null)
                return;

            existingAppointment.PatientId = appointment.PatientId;
            existingAppointment.DoctorId = appointment.DoctorId;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;
            existingAppointment.Description = appointment.Description;
            existingAppointment.Status = appointment.Status;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetDoctorAppointmentsAsync(
            int doctorId,
            DateTime appointmentDate)
        {
            var startOfDay = appointmentDate.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.Appointments
                .Where(a =>
                    a.DoctorId == doctorId &&
                    a.AppointmentDate >= startOfDay &&
                    a.AppointmentDate < endOfDay)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}