using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Interfaces
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllDoctorsAsync();

        Task<Doctor?> GetDoctorByIdAsync(int id);

        Task AddDoctorAsync(Doctor doctor);

        Task UpdateDoctorAsync(Doctor doctor);

        Task DeleteDoctorAsync(int id);

        Task<List<Doctor>> SearchDoctorsAsync(string searchTerm);

        Task<List<Doctor>> GetInactiveDoctorsAsync();

        Task ActivateDoctorAsync(int id);
    }
}