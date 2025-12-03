using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs;

namespace Interfaces.IManagers
{
    public interface IDepartmentManager
    {
        Task<Result<IList<DepartmentResponse>> GetAllAsync();
        Task<Result> AddAsync(DepartmentCreate dto);
    }
}
