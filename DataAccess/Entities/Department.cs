using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class Department
    {
        public int DeptartmentId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime CreatedOn { get; set; }
        public IList<Doctor> Doctors { get; set; } = new List<Doctor>();

    }
}
