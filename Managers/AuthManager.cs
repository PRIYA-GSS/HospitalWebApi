using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces.IManagers;
using Models.Constants;
using Models.DTOs;
using DataAccess.Entities;
using Interfaces.IRepository;
namespace Managers
{
    public class AuthManager:IAuthManager
    {
        private readonly IMapper _mapper;
        private readonly IBaseRepository<Patient> _repo;
        private readonly UserManager<AppUser> _usermanager;
        public AuthManager(IMapper mapper, UserManager<AppUser> usermanager)
        {
            _mapper = mapper;
            _usermanager = usermanager;

        }
        public async Task<Result<PatientResponse>> RegisterAsync(Register dto)
        {
            var user = await _usermanager.FindByEmailAsync(dto.Email);
            if (user != null) return new Result<PatientResponse> { Success = false, Message = ErrorConstants.Exists };
            var user = new AppUser
            {
                FullName = dto.FullName,
                Email=dto.Email,
                Password=dto.Password,
                Phone=dto.Phone
            };
            var result = await _usermanager.CreateAsync(user);
            var patient= new Patient
            {

            }
            
        }
    }
}
