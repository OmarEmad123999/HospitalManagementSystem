using HospitalManagementSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.DTOS
{
    public class DoctorDTO
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public string Specialty { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Phone]
        public string Phone { get; set; }

        public decimal TotalRevenue { get; set; }

        public List<AppointmentDTO> Appointments { get; set; }
    }
    public class DepartmentDoctorDTO
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public string Specialty { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Phone]
        public string Phone { get; set; }
    }
}
