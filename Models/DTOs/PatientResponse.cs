using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class PatientResponse
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string UserId { get; set; }
        public IList<string> AppointmentDoctor { get; set; } = new List<string>();
    }
}
