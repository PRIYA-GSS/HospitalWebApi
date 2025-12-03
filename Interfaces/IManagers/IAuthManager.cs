using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models.DTOs;
namespace Interfaces.IManagers
{
    public interface IAuthManager
    {
        Task<Result<PatientResponse>> RegisterPatient(Register dto);
        Task<Result<AuthResponse>> LoginPatient(Login dto);
        Task<Result<AuthResponse>> GetNewToken(string refreshToken);
        Task<Result> AssignNewRole(string UserName, string RoleName);
    }
}
