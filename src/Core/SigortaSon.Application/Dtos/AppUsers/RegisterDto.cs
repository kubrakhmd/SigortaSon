using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SigortaSon.Application.DTOs.AppUsers
{
    public record RegisterDto(
        string FullName,
        string Phone,
        string Password
        );
}
