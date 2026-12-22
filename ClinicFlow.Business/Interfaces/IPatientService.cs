using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Interfaces
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllPatientsAsync();

        Task<List<Patient>> SearchPatientsAsync(string searchTerm);

        Task<Patient?> GetPatientByIdAsync(int id);

        Task AddPatientAsync(Patient patient);

        Task UpdatePatientAsync(Patient patient);

        Task DeletePatientAsync(int id);
    }
}