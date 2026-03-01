
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SigortaSon.Application.Abstraction.Services;
using SigortaSon.Domain.Entities;


namespace SigortaSon.Infrastructure.Implementations.Services
{
    internal class TokenHandler:ITokenHandler
    {
        private readonly IConfiguration _configuration;

        public TokenHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public TokenHandleDto CreateToken(AppUser user, IEnumerable<Claim> claims, int minutes)
        {


            SymmetricSecurityKey securitykey = new SymmetricSecurityKey(Encoding.ASCII
                .GetBytes(_configuration["JWT:secretkey"]));

            SigningCredentials credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken securitytoken = new JwtSecurityToken(
                issuer: _configuration["JWT:issuer"],
                audience: _configuration["JWT:audience"],
                expires: DateTime.Now.AddMinutes(minutes),
                notBefore: DateTime.Now,
                claims: claims,
                signingCredentials: credentials
                );

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            //string token = handler.WriteToken(securitytoken);

            TokenHandleDto dto = new TokenHandleDto(handler.WriteToken(securitytoken), securitytoken.ValidTo, user.UserName, CreateRefreshToken(), securitytoken.ValidTo.AddMinutes(minutes / 4));
            return dto;
        }

        public string CreateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }

    }
}
