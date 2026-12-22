using ClinicFlow.DataAccess.Context;
using ClinicFlow.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicFlow.DataAccess.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly ClinicFlowDbContext _context;

        public PatientRepository(ClinicFlowDbContext context)
        {
            _context = context;
        }

        // Tüm hastaları listele
        public async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients
                .AsNoTracking()
                .ToListAsync();
        }
        // Hasta arama
        public async Task<List<Patient>> SearchAsync(string searchTerm)
        {
            return await _context.Patients
                .AsNoTracking()
                .Where(p =>
                    p.FirstName.Contains(searchTerm) ||
                    p.LastName.Contains(searchTerm) ||
                    p.IdentityNumber.Contains(searchTerm))
                .ToListAsync();
        }

        // ID ile hasta getir
        public async Task<Patient?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Yeni hasta ekle
        public async Task AddAsync(Patient patient)
        {
            patient.CreatedAt = DateTime.Now;
            patient.IsActive = true;

            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();
        }

        // Hasta güncelle
        public async Task UpdateAsync(Patient patient)
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }

        // Hasta sil
        public async Task DeleteAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
        }
    }
}