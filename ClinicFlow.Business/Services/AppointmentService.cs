using ClinicFlow.Business.Interfaces;
using ClinicFlow.DataAccess.Repositories;
using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorScheduleRepository _scheduleRepository;

        private const int AppointmentDurationMinutes = 15;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IDoctorScheduleRepository scheduleRepository)
        {
            _appointmentRepository = appointmentRepository;
            _scheduleRepository = scheduleRepository;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _appointmentRepository.GetAllAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _appointmentRepository.GetByIdAsync(id);
        }

        private async Task<bool> IsAppointmentValidAsync(Appointment appointment)
        {
            if (appointment.AppointmentDate <= DateTime.Now)
                return false;

            var schedule = await _scheduleRepository.GetByDoctorAndDayAsync(
                appointment.DoctorId,
                appointment.AppointmentDate.DayOfWeek);

            if (schedule == null || !schedule.IsAvailable)
                return false;

            var appointmentStart = appointment.AppointmentDate.TimeOfDay;
            var appointmentEnd = appointmentStart.Add(
                TimeSpan.FromMinutes(AppointmentDurationMinutes));

            if (appointmentStart < schedule.StartTime ||
                appointmentEnd > schedule.EndTime)
                return false;

            var existingAppointments =
                await _appointmentRepository.GetDoctorAppointmentsAsync(
                    appointment.DoctorId,
                    appointment.AppointmentDate);

            foreach (var existing in existingAppointments)
            {
                if (existing.Id == appointment.Id ||
                    existing.Status == AppointmentStatus.IptalEdildi)
                    continue;

                var existingStart = existing.AppointmentDate;
                var existingEnd = existingStart.AddMinutes(
                    AppointmentDurationMinutes);

                if (appointment.AppointmentDate < existingEnd &&
                    appointment.AppointmentDate.AddMinutes(
                        AppointmentDurationMinutes) > existingStart)
                {
                    return false;
                }
            }

            return true;
        }

        public async Task<bool> CreateAsync(Appointment appointment)
        {
            if (!await IsAppointmentValidAsync(appointment))
                return false;

            await _appointmentRepository.AddAsync(appointment);
            return true;
        }

        public async Task<bool> UpdateAsync(Appointment appointment)
        {
            if (!await IsAppointmentValidAsync(appointment))
                return false;

            await _appointmentRepository.UpdateAsync(appointment);
            return true;
        }

        public async Task<bool> CancelAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return false;

            appointment.Status = AppointmentStatus.IptalEdildi;

            await _appointmentRepository.UpdateAsync(appointment);
            return true;
        }
    }
}