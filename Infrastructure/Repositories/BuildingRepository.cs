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
    using Microsoft.EntityFrameworkCore;

    public class BuildingRepository : GenericRepository<Building>, IBuildingRepository
    {
        private readonly AppIdentityDbContext _context;

        public BuildingRepository(AppIdentityDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Building>> GetBuildingsByNames(IEnumerable<string> names)
        {
            return await _context.Buildings
                .Where(b => names.Contains(b.Name))
                .ToListAsync();
        }

        public async Task<List<Building>> GetBuildingsWithRoomsAndStudents(IEnumerable<string> names)
        {
            return await _context.Buildings
                .Include(b => b.Rooms)
                .ThenInclude(r => r.Students)
                .Where(b => names.Contains(b.Name))
                .ToListAsync();
        }

        public async Task<List<string>> GetBuildingNames()
        {
            return await _context.Buildings
                .Select(b => b.Name)
                .ToListAsync();
        }
    }

}
