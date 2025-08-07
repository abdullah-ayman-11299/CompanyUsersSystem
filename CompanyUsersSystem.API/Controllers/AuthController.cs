using CompanyUsersSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyUsersSystem.API.Controllers
{
    public class AuthController : Controller
    {
        private readonly TokenServices tokenService;
        // simple in-memory storage
        private static string _storedRefreshToken = "";
        public AuthController(TokenServices tokenService)
        {
            this.tokenService = tokenService;
        }

        [HttpPost("login_token")]
        public IActionResult login()
        {
            var accessToken = tokenService.GenerateAccessToken("user1");
            var refreshToken = tokenService.GenerateRefreshToken();

            _storedRefreshToken = refreshToken;
            return Ok(new {accessToken,refreshToken});
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody]string refreshToken)
        {
            if(refreshToken != _storedRefreshToken)
            {
                return Unauthorized();
            }

            var accessToken = tokenService.GenerateAccessToken(refreshToken);
            return Ok(new {accessToken});
        }
    }
}
