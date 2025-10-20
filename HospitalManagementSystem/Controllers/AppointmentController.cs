using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.IRepos;
using HospitalManagementSystem.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        readonly IAppointmentRepo _apporepo;
        public AppointmentController(IAppointmentRepo appointmentRepo)
        {
            _apporepo = appointmentRepo;
        }

        [HttpGet("revenue-summary")]
        public async Task<IActionResult> GetRevenueSummary()
        {
            var appointments = await _apporepo.GetRevenueSummaryAsync();

            var summary = appointments
                .GroupBy(a => a.Doctor.Department)
                .Select(g => new
                {
                    DepartmentName = g.Key.Name,
                    TotalRevenue = g.Sum(a => a.Fee),
                    Doctors = g.GroupBy(a => a.Doctor)
                               .Select(dg => new
                               {
                                   DoctorName = dg.Key.Name,
                                   TotalRevenue = dg.Sum(a => a.Fee),
                                   Appointments = dg.Select(a => new
                                   {
                                       a.AppointmentDate,
                                       a.Fee,
                                       PatientName = a.Patient.Name
                                   }).ToList()
                               }).ToList()
                })
                .OrderByDescending(d => d.TotalRevenue)
                .ToList();

            return Ok(summary);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAppointment(int id , AppointmentUpdateDto dto)
        {
            var appoint = await _apporepo.GetByIdAsync(id);
            if (appoint == null) return NotFound();

            if (dto.Fee < 0) return BadRequest();
            appoint.Fee = dto.Fee;
            appoint.Status=dto.Status;
             _apporepo.Update(appoint);
            await _apporepo.SaveChangesAsync();
            return Ok(appoint);
        }
    }
}
