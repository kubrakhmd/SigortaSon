using SigortaSon.Application.DTOs.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SigortaSon.Application.Abstraction.Services
{
    public interface ITokenHandler
    {
        TokenHandleDto CreateToken(AppUser user, IEnumerable<Claim> claims, int minutes);
        string CreateRefreshToken();
    }
}
