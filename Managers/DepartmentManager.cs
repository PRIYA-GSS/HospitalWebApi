using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces.IManagers;
using Interfaces.IRepository;
using Automapper;
using Models.DTOs;
using DataAccess.Entities;
using Models.Constants;
namespace Managers
{
    public class DepartmentManager : IDepartmentManager
    {
        private readonly IMapper _mapper;
        private readonly IBaseRepository<Department> _repo;
        public DepartmentManager(IMapper mapper, IBaseRepository<Department> repo)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<Result<IList<DepartmentResponse>>> GetAllAsync()
        {
           
            
                var departments = await _repo.GetAllAsync();
                var deptresponse = _mapper.Map<IList<DepartmentResponse>>(departments);
                return new Result<IList<DepartmentResponse>> { Success = true, Message = ErrorConstants.Retrieved, Data = deptresponse };
            
           
        }
        public async Task<Result> AddAsync(DepartmentCreate dto)
        {
            
                var department = _mapper.Map<Department>(dto);
                await _repo.AddAsync(department);
                return new Result { Success = true, Message = ErrorConstants.Added };
           
        }
    }
}
