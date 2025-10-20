using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.IRepos;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repos
{
    public class AppointmentRepo : GenericRepo<Appointment>, IAppointmentRepo
    {
        readonly AppDbContext _db;
        public AppointmentRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Appointment>> GetRevenueSummaryAsync()
        {
            return await _db.Appointments.Include(x=> x.Doctor).ThenInclude(x=> x.Department)
                .Include(x=> x.Patient).ToListAsync();
        }
    }
}
