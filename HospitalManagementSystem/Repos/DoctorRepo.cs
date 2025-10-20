using HospitalManagementSystem.IRepos;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repos
{
    public class DoctorRepo : GenericRepo<Doctor>, IDoctorRepo
    {
        readonly AppDbContext _db;
        public DoctorRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsWithInfoAsync()
        {
            return await _db.Doctors.Include(x=> x.Department).Include(x=> x.Appointments).ToListAsync();
        }

        public async Task<Doctor?> GetDoctorById(int id)
        {
            return await _db.Doctors.Include(x=>x.Appointments).FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsBySpecialtyAsync(string specialty)
        {
            return await _db.Doctors.Include(x=> x.Department)
                .Include(x=> x.Appointments).Where(x=> x.Specialty == specialty).ToListAsync();
        }
    }
}
