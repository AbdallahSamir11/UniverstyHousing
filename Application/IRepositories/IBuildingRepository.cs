
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IBuildingRepository : IGenericRepository<Building>
    {
        Task<List<Building>> GetBuildingsByNames(IEnumerable<string> names);
        Task<List<Building>> GetBuildingsWithRoomsAndStudents(IEnumerable<string> names);
        Task<List<string>> GetBuildingNames();
    }
}
