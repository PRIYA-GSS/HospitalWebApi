using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public decimal Fee { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }=DateTime.Now;
        public IList<Appointment> Appointments { get; set; } = new List<Appointment>();

    }
}
