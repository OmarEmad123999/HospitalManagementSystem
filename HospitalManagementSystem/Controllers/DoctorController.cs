using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        readonly IDoctorRepo _doctorRepo;
        public DoctorController(IDoctorRepo doctorRepo)
        {
            _doctorRepo = doctorRepo;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllDoctorsWithInfo()
        {
            var docs = await _doctorRepo.GetAllDoctorsWithInfoAsync();

            if (docs == null) return NotFound();

            var doctors = docs.Select(x => new DoctorDTO

            {
                Id= x.Id,
                Name=x.Name,
                Specialty=x.Specialty,
                DepartmentId=x.DepartmentId,
                Phone=x.Phone,
                Appointments= x.Appointments.Select(a=> new AppointmentDTO
                {
                    AppointmentId = a.Id,
                    AppointmentDate=a.AppointmentDate,
                    Fee=a.Fee

                }).ToList(),
                TotalRevenue=x.Appointments.Sum(f=> f.Fee)
            }).OrderByDescending(x=> x.TotalRevenue).ToList();
            return Ok(doctors);
           
        }
        [HttpGet("{specialty}")]
        public async Task<IActionResult> GetDoctorsBySpecialty(string specialty)
        {
            var doc = await _doctorRepo.GetDoctorsBySpecialtyAsync(specialty);
            if(doc == null) return NotFound();

            var doctors = doc.Select(x => new DoctorDTO
            {
                Id = x.Id,
                Name = x.Name,
                Specialty = x.Specialty,
                DepartmentId = x.DepartmentId,
                Phone = x.Phone,
                Appointments = x.Appointments.Select(a => new AppointmentDTO
                {
                    AppointmentId = a.Id,
                    AppointmentDate = a.AppointmentDate,
                    Fee = a.Fee

                }).ToList(),
                TotalRevenue = x.Appointments.Sum(f => f.Fee)
            }).OrderByDescending(x => x.TotalRevenue).ToList();
            return Ok(doctors);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteById(int id)
        {
            var doc = await _doctorRepo.GetDoctorById(id);

            if(doc == null) return NotFound();
            if (doc.Appointments != null && doc.Appointments.Any())
                return BadRequest("Canot Delete this doctor");
            _doctorRepo.Delete(doc);
            await _doctorRepo.SaveChangesAsync();
            return Ok();
        }
    }
}
