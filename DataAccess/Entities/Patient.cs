using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public string UserId { get; set; }
        public AppUser AppUser { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedOn { get; set; }= DateTime.Now;
        public IList<Appointment> Appointments{ get; set; } = new List<Appointment>();

    }
}
