using Domain.Entities.Students;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.IRepositories;

namespace Infrastructure.Repositories
{
    public class RoomRepository : GenericRepository<Room>, IRoomRepository
    {
        public RoomRepository(AppIdentityDbContext context) : base(context) { }

        public async Task<List<Room>> GetRoomsByBuildingAndNumbersAsync(int buildingId, List<int> roomNumbers) =>
            await _dbSet.Where(r => r.BuildingId == buildingId && roomNumbers.Contains(r.RoomNumber)).ToListAsync();

        public async Task<List<Room>> GetRoomsByBuildingNameAsync(string buildingName) =>
            await _dbSet.Include(r => r.Building)
                        .Where(r => r.Building.Name == buildingName)
                        .ToListAsync();

        public async Task<List<Room>> GetRoomsByBuildingNameAndNumbersAsync(string buildingName, List<int> roomNumbers) =>
            await _dbSet.Include(r => r.Building)
                        .Where(r => r.Building.Name == buildingName && roomNumbers.Contains(r.RoomNumber))
                        .ToListAsync();

        public async Task<bool> HasStudentsInRoomAsync(int roomId) =>
            await _context.Set<Student>().AnyAsync(s => s.RoomId == roomId);
    }
}
