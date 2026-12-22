using ClinicFlow.Entities.Entities;

namespace ClinicFlow.DataAccess.Repositories
{
    public interface IPatientRepository
    {
        Task<List<Patient>> GetAllAsync();

        Task<List<Patient>> SearchAsync(string searchTerm);

        Task<Patient?> GetByIdAsync(int id);

        Task AddAsync(Patient patient);

        Task UpdateAsync(Patient patient);

        Task DeleteAsync(int id);
    }
}