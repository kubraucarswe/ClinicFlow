using ClinicFlow.Entities.Entities;

namespace ClinicFlow.DataAccess.Repositories
{
    public interface IAppointmentRepository
    {
        Task<List<Appointment>> GetAllAsync();

        Task<Appointment?> GetByIdAsync(int id);

        Task AddAsync(Appointment appointment);

        Task UpdateAsync(Appointment appointment);

        Task<List<Appointment>> GetDoctorAppointmentsAsync(
            int doctorId,
            DateTime appointmentDate);
    }
}