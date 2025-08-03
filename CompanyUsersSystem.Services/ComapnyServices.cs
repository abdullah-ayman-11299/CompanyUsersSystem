using CompanyUsersSystem.Data.Domain;
using CompanyUsersSystem.Data.DTO_s;
using CompanyUsersSystem.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace CompanyUsersSystem.Services
{
    public class ComapnyServices
    {
        private readonly ICompanyRepository repository;

        public ComapnyServices(ICompanyRepository repository)
        {
            this.repository = repository;
        }

        public async Task<string> RegisterCompanyAsync(CompanySignUpDTO companySignUpDTO)
        {
            var company = await repository.GetByEmailAsync(companySignUpDTO.Email);
            if (company != null)
            {
                throw new Exception("Email alredy in use");
            }

            var otp = new Random().Next(100000, 999999).ToString();

            string? logoPath = null;
            if(companySignUpDTO.Logo != null)
            {
                var fileName = $"{Guid.NewGuid()}_{companySignUpDTO.Logo.FileName}";
                var path = Path.Combine("wwwroot","logos",fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await companySignUpDTO.Logo.CopyToAsync(stream);
                logoPath = path;
            }

            var companyToSave = new Company
            {
                NameAr = companySignUpDTO.NameAr,
                NameEn = companySignUpDTO.NameEn,
                Email = companySignUpDTO.Email,
                Phone = companySignUpDTO.Phone,
                WebSiteUrl = companySignUpDTO.WebSiteUrl,
                LogoPath = logoPath,
                OTP = otp,
                OTPExpiry = DateTime.UtcNow.AddMinutes(10)
            };

            await repository.AddAsync(companyToSave);
            await repository.SaveChangesAsync();

            //Send OTP to dto.Email
            return otp;
        }

        public async Task<bool> ValidateOtpAsync(string email , string otp)
        {
            var company = await repository.GetByEmailAsync(email);
            if (company == null || company.OTP != otp || company.OTPExpiry < DateTime.UtcNow)
            {
                return false;
            }

            company.IsVerified = true;
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetPasswordAsync(string email, string password)
        {
            var company = await repository.GetByEmailAsync(email);
            if (company == null || !company.IsVerified)
            {
                return false;
            }

            company.HashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<Company?> AuthenticateAsync(string email , string password)
        {
            var company = await repository.GetByEmailAsync(email);
            if (company == null || !BCrypt.Net.BCrypt.Verify(password,company.HashedPassword))
            {
                return null;
            }
            return company;
        }
    }
}
