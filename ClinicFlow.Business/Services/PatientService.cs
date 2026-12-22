using ClinicFlow.Business.Interfaces;
using ClinicFlow.DataAccess.Repositories;
using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllAsync();
        }

        public async Task<List<Patient>> SearchPatientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await _patientRepository.GetAllAsync();

            return await _patientRepository.SearchAsync(searchTerm.Trim());
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçersiz hasta numarası.");

            return await _patientRepository.GetByIdAsync(id);
        }

        public async Task AddPatientAsync(Patient patient)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));

            if (string.IsNullOrWhiteSpace(patient.IdentityNumber))
                throw new ArgumentException("TC kimlik numarası boş bırakılamaz.");

            if (patient.IdentityNumber.Length != 11 ||
                !patient.IdentityNumber.All(char.IsDigit))
                throw new ArgumentException("TC kimlik numarası 11 rakamdan oluşmalıdır.");

            if (string.IsNullOrWhiteSpace(patient.FirstName))
                throw new ArgumentException("Ad alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(patient.LastName))
                throw new ArgumentException("Soyad alanı boş bırakılamaz.");

            await _patientRepository.AddAsync(patient);
        }

        public async Task UpdatePatientAsync(Patient patient)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));

            if (patient.Id <= 0)
                throw new ArgumentException("Geçersiz hasta numarası.");

            if (string.IsNullOrWhiteSpace(patient.FirstName) ||
                string.IsNullOrWhiteSpace(patient.LastName))
                throw new ArgumentException("Ad ve soyad boş bırakılamaz.");

            await _patientRepository.UpdateAsync(patient);
        }

        public async Task DeletePatientAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçersiz hasta numarası.");

            await _patientRepository.DeleteAsync(id);
        }
    }
}