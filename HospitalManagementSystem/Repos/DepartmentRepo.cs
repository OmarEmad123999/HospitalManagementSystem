using HospitalManagementSystem.IRepos;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Repos
{
    public class DepartmentRepo : GenericRepo<Department>, IDepartmentRepo
    {
        readonly AppDbContext _db;
        public DepartmentRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsWithInfo()
        {
            return await _db.Departments.Include(x=> x.Doctors).ToListAsync();
        }

        public async Task<Department?> GetDepartmentWithDoctorsAsync(int id)
        {
            return await _db.Departments
                 .Include(d => d.Doctors)
                 .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
