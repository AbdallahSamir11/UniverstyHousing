using Application.IRepositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class PhaseRepository : GenericRepository<Phase>, IPhaseRepository
    {
        public PhaseRepository(AppIdentityDbContext context) : base(context) { }

        public async Task<Phase?> GetByNameAsync(string name) =>
            await _dbSet.FirstOrDefaultAsync(p => p.PhaseName.ToLower() == name.ToLower());

        public async Task<bool> IsPhaseOpenedAsync(string name)
        {
            var phase = await _dbSet.FirstOrDefaultAsync(p => p.PhaseName.ToLower() == name.ToLower());
            return phase != null && phase.IsOpened;
        }
    }
}
