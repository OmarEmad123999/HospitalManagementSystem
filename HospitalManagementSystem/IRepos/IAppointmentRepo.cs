using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.IRepos
{
    public interface IAppointmentRepo:IGenericRepo<Appointment>
    {
        public Task<IEnumerable<Appointment>> GetRevenueSummaryAsync();
    }
}
