using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs;

namespace Interfaces.IManagers
{
    public interface IDoctorManager
    {
      
        Task<Result<DoctorWithDepartment>> GetById(int id);
        Task<Result<IList<DoctorWithDepartment>>> GetActiveDoctors();
        Task<Result> AddAsync(DoctorCreate dto);
        Task<Result> UpdateAsync(DoctorUpdate dto);
        
        Task<Result> DeleteAsync(int id);
    }
}
