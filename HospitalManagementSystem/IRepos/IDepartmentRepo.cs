using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.IRepos
{
    public interface IDepartmentRepo :IGenericRepo<Department>
    {
        public Task<IEnumerable<Department>> GetAllDepartmentsWithInfo();
        public Task<Department?> GetDepartmentWithDoctorsAsync(int id);
    }
}
