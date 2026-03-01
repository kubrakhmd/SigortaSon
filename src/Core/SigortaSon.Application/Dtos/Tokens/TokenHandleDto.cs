

namespace SigortaSon.Application.DTOs.Tokens
{
    public record TokenHandleDto
    (
        string Token,
        DateTime Expires,
        string UserName,
        string RefreshToken,
        DateTime RefreshExpireTime
    );
}
