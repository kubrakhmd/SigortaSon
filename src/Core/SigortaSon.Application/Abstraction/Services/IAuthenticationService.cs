using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SigortaSon.Application.DTOs.AppUsers;
using SigortaSon.Application.DTOs.Tokens;

namespace SigortaSon.Application.Abstractions.Services
{
    public interface IAuthenticationService
    {
        Task RegisterAsync(RegisterDto userDto);
        Task<TokenHandleDto> LoginAsync(LoginDto userDto);
        Task<TokenHandleDto> LoginByRefreshToken(string refresh);
    }
}
