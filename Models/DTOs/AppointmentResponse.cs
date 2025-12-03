using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class AppointmentResponse
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime  AppointmentDate { get; set; }
        public enum Status { Scheduled,Cancelled, Completed}
        public Status AptStatus { get; set; }
    }
}
