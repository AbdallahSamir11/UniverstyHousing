using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IPhaseRepository : IGenericRepository<Phase>
    {
        Task<Phase?> GetByNameAsync(string name);
        Task<bool> IsPhaseOpenedAsync(string name);
    }
}
