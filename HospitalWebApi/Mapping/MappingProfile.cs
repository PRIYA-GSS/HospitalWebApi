using AutoMapper;
using Models.DTOs;
using DataAccess.Entities;
namespace HospitalWebApi.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //Department
            CreateMap<DepartmentCreate, Department>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.DeptName))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.DeptCode));
            CreateMap<Department, DepartmentResponse>()
               .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Name))
               .ForMember(dest => dest.DeptCode, opt => opt.MapFrom(src => src.Code));
            CreateMap<DepartmentUpdate, Department>();
            //Doctor

            CreateMap<DoctorCreate, Doctor>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LName));
            CreateMap<DoctorUpdate, Doctor>()
               .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FName))
               .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LName));
            CreateMap<Doctor, DoctorWithDepartment>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.DepartmentCode, opt => opt.MapFrom(src => src.Department.Code))
                .AfterMap((src, dest) =>
                {
                    dest.FullName = src.FirstName + src.LastName;
                });

            //Appointment
            CreateMap<AppointmentCreate, Appointment>();
            CreateMap<Appointment, AppointmentResponse>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FirstName + src.Doctor.LastName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Doctor.Department.Name));
            CreateMap<AppointmentUpdate, Appointment>();


            //Patient

            CreateMap<PatientUpdate, Patient>();
            CreateMap<Patient, PatientResponse>();
        }
    }
}
