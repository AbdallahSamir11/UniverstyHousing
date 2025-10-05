using Application.Dtos.RoomDtos;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniverstyHousing.ViewModels;
using UniverstyHousing.ViewModels.RoomViewModels;

namespace UniverstyHousing.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpPost("AddOrUpdateRooms")]
        public async Task<ResponseViewModel<string>> AddOrUpdateRooms([FromBody] RoomViewModel viewModel)
        {
            var dto = new RoomDto
            {
                BuildingName = viewModel.BuildingName,
                RoomNumbers = viewModel.RoomNumbers,
                Capacity = viewModel.Capacity
            };

            var response = await _roomService.AddNewRoomAsync(dto);

            return response.IsSuccess
                ? ResponseViewModel<string>.Success(response.Message)
                : ResponseViewModel<string>.Fail(response.Message);
        }

        [HttpDelete("DeleteRooms")]
        public async Task<ResponseViewModel<string>> DeleteRooms([FromBody] DeleteRoomsViewModel viewModel)
        {
            var dto = new DeleteRoomsDto
            {
                BuildingName = viewModel.BuildingName,
                RoomNumbers = viewModel.RoomNumbers
            };

            var response = await _roomService.DeleteRoomsAsync(dto);

            return response.IsSuccess
                ? ResponseViewModel<string>.Success(response.Message)
                : ResponseViewModel<string>.Fail(response.Message);
        }

        [HttpGet("GetRooms")]
        public async Task<ResponseViewModel<List<RoomViewModel>>> GetRooms([FromQuery] string? buildingName, [FromQuery] int? floor)
        {
            var response = await _roomService.GetRoomsAsync(buildingName, floor);

            if (!response.IsSuccess)
                return ResponseViewModel<List<RoomViewModel>>.Fail(response.Message);

            var result = response.Data.Select(r => new RoomViewModel
            {
                BuildingName = r.BuildingName,
                RoomNumbers = r.RoomNumbers,
                Capacity = r.Capacity
            }).ToList();

            return ResponseViewModel<List<RoomViewModel>>.Success(result);
        }
    }
}
