using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IRoomRepository : IGenericRepository<Room>
    {
        Task<List<Room>> GetRoomsByBuildingAndNumbersAsync(int buildingId, List<int> roomNumbers);
        Task<List<Room>> GetRoomsByBuildingNameAsync(string buildingName);
        Task<List<Room>> GetRoomsByBuildingNameAndNumbersAsync(string buildingName, List<int> roomNumbers);
        Task<bool> HasStudentsInRoomAsync(int roomId);
    }
}
