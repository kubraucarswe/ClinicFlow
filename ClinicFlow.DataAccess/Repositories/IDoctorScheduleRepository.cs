using ClinicFlow.Entities.Entities;

namespace ClinicFlow.DataAccess.Repositories
{
    public interface IDoctorScheduleRepository
    {
        Task<List<DoctorSchedule>> GetAllAsync();

        Task<DoctorSchedule?> GetByIdAsync(int id);

        Task<DoctorSchedule?> GetByDoctorAndDayAsync(int doctorId, DayOfWeek dayOfWeek);

        Task<bool> ExistsAsync(int doctorId, DayOfWeek dayOfWeek, int? excludeId = null);

        Task AddAsync(DoctorSchedule schedule);

        Task UpdateAsync(DoctorSchedule schedule);

        Task DeleteAsync(int id);
    }
}
