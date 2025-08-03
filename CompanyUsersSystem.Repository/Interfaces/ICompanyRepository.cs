using CompanyUsersSystem.Data.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyUsersSystem.Repository.Interfaces
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByEmailAsync(string email);
        Task AddAsync(Company company);
        Task SaveChangesAsync();
    }
}
