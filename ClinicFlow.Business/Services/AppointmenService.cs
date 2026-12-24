using ClinicFlow.Business.Interfaces;
using ClinicFlow.DataAccess.Repositories;
using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _appointmentRepository.GetAllAsync();
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _appointmentRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Appointment appointment)
        {
            // Randevu oluşturma kurallarını sonraki adımda ekleyeceğiz.
            await _appointmentRepository.AddAsync(appointment);
            return true;
        }

        public async Task<bool> UpdateAsync(Appointment appointment)
        {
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