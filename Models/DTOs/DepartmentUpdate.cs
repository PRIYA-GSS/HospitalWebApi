using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class DepartmentUpdate
    {
        public int DeptartmentId { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
