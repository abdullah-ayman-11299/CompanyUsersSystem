using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyUsersSystem.Data.Domain
{
    public class Company
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        [Required]
        public string Email {  get; set; }
        public string? Phone { get; set; } = string.Empty;
        public string? WebSiteUrl { get; set; } = string.Empty;
        public string? LogoPath { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
        public string? OTP { get; set; } = string.Empty;
        public DateTime? OTPExpiry { get; set; }
        [Required]
        public string? HashedPassword { get; set; } = string.Empty;


    }
}
