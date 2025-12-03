using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public  class PatientUpdate
    {
        public int PatientId { get; set; }
        public string? FirstName { get; set; }
        public string?  LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

    }
}
