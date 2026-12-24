using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Interfaces
{
    public interface IDoctorScheduleService
    {
        Task<List<DoctorSchedule>> GetAllAsync();

        Task<DoctorSchedule?> GetByIdAsync(int id);

        Task<bool> CreateAsync(DoctorSchedule schedule);

        Task<bool> UpdateAsync(DoctorSchedule schedule);

        Task<bool> DeleteAsync(int id);
    }
}
