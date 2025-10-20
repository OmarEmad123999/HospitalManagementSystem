using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        readonly IDepartmentRepo _debrepo;
        public DepartmentController(IDepartmentRepo debrepo)
        {
            _debrepo = debrepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var department =await _debrepo.GetAllDepartmentsWithInfo();

            if(department == null) return NotFound();
            var departments = department.Select(x => new DepartmentDTO

            {
                Id = x.Id,
                Name = x.Name,
                Location= x.Location,
                numberofdoctors=x.Doctors.Count(),
                Doctors=x.Doctors.Select(d=> new DepartmentDoctorDTO
                {     
                    Id=d.Id,
                    Name=d.Name,
                    Specialty=d.Specialty,
                    Phone =d.Phone,
                  DepartmentId=d.DepartmentId
                }).ToList(),
            }).OrderByDescending(x=> x.numberofdoctors);
            return Ok( departments );
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
           var dep = await _debrepo.GetDepartmentWithDoctorsAsync(id);
            if(dep == null) return NotFound();
            if (dep.Doctors.Any()) return BadRequest("Cannot delete it");
            _debrepo.Delete(dep);
            _debrepo.SaveChangesAsync();
            return Ok();
        }
    }
}
