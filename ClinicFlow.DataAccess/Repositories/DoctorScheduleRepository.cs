using ClinicFlow.DataAccess.Context;
using ClinicFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.DataAccess.Repositories
{
    public class DoctorScheduleRepository : IDoctorScheduleRepository
    {
        private readonly ClinicFlowDbContext _context;

        public DoctorScheduleRepository(ClinicFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<DoctorSchedule>> GetAllAsync()
        {
            return await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .ThenInclude(d => d.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<DoctorSchedule?> GetByIdAsync(int id)
        {
            return await _context.DoctorSchedules
                .Include(s => s.Doctor)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<DoctorSchedule?> GetByDoctorAndDayAsync(
            int doctorId,
            DayOfWeek dayOfWeek)
        {
            return await _context.DoctorSchedules
                .FirstOrDefaultAsync(s =>
                    s.DoctorId == doctorId &&
                    s.DayOfWeek == dayOfWeek);
        }

        public async Task AddAsync(DoctorSchedule schedule)
        {
            _context.DoctorSchedules.Add(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DoctorSchedule schedule)
        {
            var existingSchedule = await _context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.Id == schedule.Id);

            if (existingSchedule == null)
                return;

            existingSchedule.DoctorId = schedule.DoctorId;
            existingSchedule.DayOfWeek = schedule.DayOfWeek;
            existingSchedule.StartTime = schedule.StartTime;
            existingSchedule.EndTime = schedule.EndTime;
            existingSchedule.IsAvailable = schedule.IsAvailable;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var schedule = await _context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
                return;

            _context.DoctorSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(
            int doctorId,
            DayOfWeek dayOfWeek,
            int? excludeId = null)
        {
            return await _context.DoctorSchedules.AnyAsync(s =>
                s.DoctorId == doctorId &&
                s.DayOfWeek == dayOfWeek &&
                s.Id != excludeId);
        }
    }
}
