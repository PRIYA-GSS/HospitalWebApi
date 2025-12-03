using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class DoctorCreate
    {
        [Required,MaxLength(50)]
        public string FName { get; set; }
        [Required, MaxLength(50)]
        public string LName { get; set; }
        [Required, EmailAddress,MaxLength(100)]
        public string Email { get; set; }
        public decimal Fee { get; set; }
        public int DepartmentId { get; set; }
        public bool IsActive { get; set; }

    }
}
