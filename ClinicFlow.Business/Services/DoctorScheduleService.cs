using ClinicFlow.Business.Interfaces;
using ClinicFlow.DataAccess.Repositories;
using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly IDoctorScheduleRepository _scheduleRepository;

        public DoctorScheduleService(
            IDoctorScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public async Task<List<DoctorSchedule>> GetAllAsync()
        {
            return await _scheduleRepository.GetAllAsync();
        }

        public async Task<DoctorSchedule?> GetByIdAsync(int id)
        {
            return await _scheduleRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(DoctorSchedule schedule)
        {
            if (schedule.StartTime >= schedule.EndTime)
                return false;

            var exists = await _scheduleRepository.ExistsAsync(
                schedule.DoctorId,
                schedule.DayOfWeek);

            if (exists)
                return false;

            await _scheduleRepository.AddAsync(schedule);
            return true;
        }

        public async Task<bool> UpdateAsync(DoctorSchedule schedule)
        {
            if (schedule.StartTime >= schedule.EndTime)
                return false;

            var exists = await _scheduleRepository.ExistsAsync(
                schedule.DoctorId,
                schedule.DayOfWeek,
                schedule.Id);

            if (exists)
                return false;

            await _scheduleRepository.UpdateAsync(schedule);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var schedule = await _scheduleRepository.GetByIdAsync(id);

            if (schedule == null)
                return false;

            await _scheduleRepository.DeleteAsync(id);
            return true;
        }
    }
}