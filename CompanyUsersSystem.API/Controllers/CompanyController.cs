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

        public CompanyController(ComapnyServices services)
        {
            this.services = services;
        }

        [HttpPost("singup")]
        public async Task<IActionResult> SingUp([FromForm]CompanySignUpDTO dto)
        {
            var otp = await services.RegisterCompanyAsync(dto);
            return Ok(new {Message = "OTP sent",OTP = otp});
        }
        [HttpPost("validate-otp")]
        public async Task<IActionResult> ValidateOtp([FromBody] OtpDTO dto)
        {
            var valid = await services.ValidateOtpAsync(dto.Email , dto.OTP);
            return valid ? Ok() : BadRequest("Invalid OTP");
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
            return Ok(company);
        }
    }
}
