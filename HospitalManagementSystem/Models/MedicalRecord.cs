using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class MedicalRecord
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Diagnosis { get; set; }

        public string Prescription { get; set; }

        [Required]
        public DateTime DateIssued { get; set; }

        [Required]
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
    }
}
