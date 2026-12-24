using ClinicFlow.Entities.Entities;

namespace ClinicFlow.DataAccess.Repositories
{
    public interface IDepartmentRepository
    {
        Task<List<Department>> GetAllAsync();
    }
}