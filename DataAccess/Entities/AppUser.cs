using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public Patient Patient { get; set; }
    }
}
