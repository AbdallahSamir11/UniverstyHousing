using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IUserRepository : IGenericRepository<ApplicationUser>
    {
        Task<bool> EmailExistsAsync(string email);
        Task<ApplicationUser?> GetByEmailAsync(string email);
    }
}
