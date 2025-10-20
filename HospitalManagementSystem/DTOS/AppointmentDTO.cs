using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.DTOS
{
    public class AppointmentDTO
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Fee { get; set; }
    }
    //Summary
    public class DepartmentRevenueDto
    {
        public string DepartmentName { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<DoctorRevenueDto> Doctors { get; set; }
    }

    public class DoctorRevenueDto
    {
        public string DoctorName { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<AppointmentSummaryDto> Appointments { get; set; }
    }

    public class AppointmentSummaryDto
    {
        public DateTime AppointmentDate { get; set; }
        public decimal Fee { get; set; }
        public string PatientName { get; set; }
    }
    public class AppointmentUpdateDto
    {
        [Range(1, double.MaxValue, ErrorMessage = "Fee must be positive.")]
        public decimal Fee { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }
    }
}
