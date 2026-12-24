using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAsync();

        Task<Appointment?> GetByIdAsync(int id);

        Task<bool> CreateAsync(Appointment appointment);

        Task<bool> UpdateAsync(Appointment appointment);

        Task<bool> CancelAsync(int id);
    }
}