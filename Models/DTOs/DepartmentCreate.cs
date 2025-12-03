using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class DepartmentCreate
    {
        [Required, MaxLength(100)]
        public string DeptName { get; set; }
        [Required, MaxLength(20)]
        public string DeptCode { get; set; }

    }
}
