using CompanyUsersSystem.Data.DTO_s;
using CompanyUsersSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyUsersSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ComapnyServices services;
        private readonly TokenServices tokenServices;

        public CompanyController(ComapnyServices services,TokenServices tokenServices)
        {
            this.services = services;
            this.tokenServices = tokenServices;
        }

        [HttpPost("singup")]
        public async Task<IActionResult> SingUp([FromForm]SignUpDTO dto)
        {
            var otp = await services.RegisterCompanyAsync(dto);
            return Ok();
        }
        [HttpPost("validate-otp")]
        public async Task<IActionResult> ValidateOtp([FromBody] OtpDTO dto)
        {
            var valid = await services.ValidateOtpAsync(dto.Email , dto.OTP);
            return valid ? Ok() : BadRequest();
        }

        [HttpPost("set-password")]
        public async Task<IActionResult> SetPassword([FromBody] PasswordDTO dto)
        {
            var success = await services.SetPasswordAsync(dto.Email ,dto.Password);
            return success ? Ok() : BadRequest("Failed to set password");
        }

        [HttpPost("login")]

        public async Task<IActionResult> SetPassword([FromBody] LoginDTO dto)
        {
            var company = await services.AuthenticateAsync(dto.Email, dto.Password);
            if(company == null)return Unauthorized();

            var response = new LoginResponseDTO
            {
                NameAr = company.NameAr,
                NameEn = company.NameEn,
                Email = company.Email,
                Phone = company.Phone,
                WebSiteUrl = company.WebSiteUrl,
                Token = tokenServices.GenerateAccessToken(company.Email),
                RefreshToken = tokenServices.GenerateRefreshToken()
            };
            return Ok(response);
        }
    }
}
