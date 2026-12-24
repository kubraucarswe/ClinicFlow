using ClinicFlow.Entities.Entities;

namespace ClinicFlow.DataAccess.Repositories
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();

        Task<Doctor?> GetByIdAsync(int id);

        Task AddAsync(Doctor doctor);

        Task UpdateAsync(Doctor doctor);

        Task DeleteAsync(int id);

        Task<List<Doctor>> SearchAsync(string searchTerm);

        Task<List<Doctor>> GetInactiveDoctorsAsync();

        Task ActivateAsync(int id);
    }
}