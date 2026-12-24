using ClinicFlow.DataAccess.Context;
using ClinicFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.DataAccess.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ClinicFlowDbContext _context;

        public DoctorRepository(ClinicFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .AsNoTracking()
                .Where(d => d.IsActive)
                .ToListAsync();
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);
        }

        public async Task AddAsync(Doctor doctor)
        {
            doctor.CreatedAt = DateTime.Now;
            doctor.IsActive = true;

            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Doctor doctor)
        {
            var existingDoctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctor.Id && d.IsActive);

            if (existingDoctor == null)
                return;

            existingDoctor.FirstName = doctor.FirstName;
            existingDoctor.LastName = doctor.LastName;
            existingDoctor.LicenseNumber = doctor.LicenseNumber;
            existingDoctor.Phone = doctor.Phone;
            existingDoctor.Email = doctor.Email;
            existingDoctor.DepartmentId = doctor.DepartmentId;

            await _context.SaveChangesAsync();
        }

       

        public async Task DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor != null)
            {
                doctor.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Doctor>> SearchAsync(string searchTerm)
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .AsNoTracking()
                .Where(d => d.IsActive &&
                    (d.FirstName.Contains(searchTerm) ||
                     d.LastName.Contains(searchTerm) ||
                     d.LicenseNumber.Contains(searchTerm)))
                .ToListAsync();
        }
        public async Task<List<Doctor>> GetInactiveDoctorsAsync()
        {
            return await _context.Doctors
                .Include(d => d.Department)
                .Where(d => !d.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task ActivateAsync(int id)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
                return;

            doctor.IsActive = true;

            await _context.SaveChangesAsync();
        }
    }
}