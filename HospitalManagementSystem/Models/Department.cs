using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace HospitalManagementSystem.Models
{
    [Index(nameof(Name),IsUnique =true)]
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } 

        public string? Location { get; set; }

        public List<Doctor>? Doctors { get; set; }
    }
}
