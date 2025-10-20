using HospitalManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOS
{
    public class DepartmentDTO
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Location { get; set; }
        public int numberofdoctors { get; set; }

        public List<DepartmentDoctorDTO>? Doctors { get; set; }
    }
}
