using CompanyUsersSystem.Data;
using CompanyUsersSystem.Data.Domain;
using CompanyUsersSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyUsersSystem.Repository.Implementations
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext context;

        public CompanyRepository(AppDbContext context)
        {
            this.context = context;
        }
        public async Task AddAsync(Company company)
        {
            await context.Companies.AddAsync(company);
        }

        public async Task<Company?> GetByEmailAsync(string email)
        {
            return await context.Companies.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
