using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class DoctorUpdate
    {
        public int DoctorId { get; set; }
        [MaxLength(50)]
        public string? FName { get; set; }
        [MaxLength(50)]
        public string? LName { get; set; }
        public decimal? Fee { get; set; }

        public int? DepartmentId { get; set; }
    }
}
