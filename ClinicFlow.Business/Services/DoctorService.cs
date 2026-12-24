using ClinicFlow.Business.Interfaces;
using ClinicFlow.DataAccess.Repositories;
using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        // Tüm doktorları listele
        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            return await _doctorRepository.GetAllAsync();
        }

        // ID ile doktor getir
        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçersiz doktor numarası.");

            return await _doctorRepository.GetByIdAsync(id);
        }

        // Yeni doktor ekle
        public async Task AddDoctorAsync(Doctor doctor)
        {
            if (doctor == null)
                throw new ArgumentNullException(nameof(doctor));

            if (string.IsNullOrWhiteSpace(doctor.FirstName))
                throw new ArgumentException("Doktor adı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(doctor.LastName))
                throw new ArgumentException("Doktor soyadı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(doctor.LicenseNumber))
                throw new ArgumentException("Lisans numarası boş bırakılamaz.");

            if (doctor.DepartmentId <= 0)
                throw new ArgumentException("Doktor için bölüm seçilmelidir.");

            if (string.IsNullOrWhiteSpace(doctor.Email))
                throw new ArgumentException("E-posta adresi boş bırakılamaz.");

            await _doctorRepository.AddAsync(doctor);
        }

        // Doktor güncelle
        public async Task UpdateDoctorAsync(Doctor doctor)
        {
            if (doctor == null)
                throw new ArgumentNullException(nameof(doctor));

            if (doctor.Id <= 0)
                throw new ArgumentException("Geçersiz doktor numarası.");

            if (string.IsNullOrWhiteSpace(doctor.FirstName) ||
                string.IsNullOrWhiteSpace(doctor.LastName))
                throw new ArgumentException("Ad ve soyad boş bırakılamaz.");

            if (doctor.DepartmentId <= 0)
                throw new ArgumentException("Bölüm seçilmelidir.");

            await _doctorRepository.UpdateAsync(doctor);
        }

        // Doktoru pasife al
        public async Task DeleteDoctorAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Geçersiz doktor numarası.");

            await _doctorRepository.DeleteAsync(id);
        }

        // Doktor ara
        public async Task<List<Doctor>> SearchDoctorsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await _doctorRepository.GetAllAsync();

            return await _doctorRepository.SearchAsync(searchTerm.Trim());
        }

        public async Task<List<Doctor>> GetInactiveDoctorsAsync()
        {
            return await _doctorRepository.GetInactiveDoctorsAsync();
        }

        public async Task ActivateDoctorAsync(int id)
        {
            await _doctorRepository.ActivateAsync(id);
        }
    }
}