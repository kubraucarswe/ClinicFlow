using ClinicFlow.Entities.Entities;

namespace ClinicFlow.Business.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetAllDepartmentsAsync();
    }
}