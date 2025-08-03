using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyUsersSystem.Data.DTO_s
{
    public class CompanySignUpDTO
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string? WebSiteUrl { get; set; }
        public IFormFile? Logo { get; set; }
    }
}
