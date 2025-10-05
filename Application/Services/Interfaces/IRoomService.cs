using Application.Dtos;
using Application.Dtos.RoomDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IRoomService
    {
        Task<ResponseDto<string>> AddNewRoomAsync(RoomDto dto);
        Task<ResponseDto<string>> DeleteRoomsAsync(DeleteRoomsDto dto);
        Task<ResponseDto<List<RoomDto>>> GetRoomsAsync(string? buildingName, int? floor);
    }
}
