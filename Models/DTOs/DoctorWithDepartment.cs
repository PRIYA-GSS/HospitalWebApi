using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class DoctorWithDepartment
    {
        public int DoctorId { get; set; }
     
        public string FullName { get; set; }
        public string Email { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentCode { get; set; }
        public decimal Fee { get; set; }
    }
}
