using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.IRepos
{
    public interface IDoctorRepo:IGenericRepo<Doctor>
    {
        public Task<IEnumerable<Doctor>> GetAllDoctorsWithInfoAsync();
        public Task<IEnumerable<Doctor>> GetDoctorsBySpecialtyAsync(string specialty);
        public Task<Doctor?> GetDoctorById(int id);
    }
}
