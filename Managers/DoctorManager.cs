using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces.IManagers;
using Models.DTOs;
using DataAccess.Entities;
using Interfaces.IRepository;
using Models.Constants;
namespace Managers
{
    public class DoctorManager:IDoctorManager
    {
        private readonly IBaseRepository<Doctor> _repo;
        private readonly IMapper _mapper;


        public DoctorManager(IBaseRepository<Doctor> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<Result<IList<DoctorWithDepartment>>> GetActiveDoctors()
        {
                var doctors = await _repo.GetAllAsync();
                var filtered = doctors.Where(x => x.IsActive == true);
                var response = _mapper.Map<IList<DoctorWithDepartment>>(filtered);
                return new Result<IList<DoctorWithDepartment>> { Success = true, Message = ErrorConstants.Retrieved, Data = response };
            
           
        }
        public async Task<Result<DoctorWithDepartment>> GetById(int id)
        {
            try
            {
                var doctor = await _repo.GetByIdAsync(id);
                var response = _mapper.Map<DoctorWithDepartment>(doctor);
                return new Result<DoctorWithDepartment> { Success = true, Message = ErrorConstants.Retrieved, Data = response };
            }
            catch (Exception ex)
            {
                return new Result<DoctorWithDepartment> { Success = false, Message = ErrorConstants.UnSuccess };
            }
        }
        public async Task<Result> AddAsync(DoctorCreate dto)
        {
            var doctor= _mapper.Map<Doctor>(dto);
            await _repo.AddAsync(doctor);
            return new Result { Success = true, Message = ErrorConstants.Added };

        }
        public async Task<Result> UpdateAsync(DoctorUpdate dto)
        {
            var doctor = await _repo.GetByIdAsync(dto.DoctorId);
            if (doctor == null)
                return new Result { Success = false, Message = ErrorConstants.Invalid };
            _mapper.Map(dto, doctor);
            await _repo.UpdateAsync(doctor);
            return new Result { Success = true, Message = ErrorConstants.Updated };
        }
        public async Task<Result> DeleteAsync(int id)
        {
            try
            {
                await _repo.DeleteAsync(id);
                return new Result { Success = true, Message = ErrorConstants.Deleted };
            }
            catch (Exception ex) { return new Result {Success=false, Message=ErrorConstants.Invalid }; }


        }

    }
}
