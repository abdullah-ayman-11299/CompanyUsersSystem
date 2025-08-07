using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyUsersSystem.Data.DTO_s
{
    public class LoginResponseDTO
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; } = string.Empty;
        public string? WebSiteUrl { get; set; } = string.Empty;
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}
