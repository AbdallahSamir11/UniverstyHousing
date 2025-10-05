using Application.Dtos.BuildingDtos;
using Application.Dtos.RoomDtos;
using Domain.Entities.Students;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Application.Dtos.PhaseDtos;
using Application.Dtos.AttendanceDtos;
using Application.Dtos.StudentDtos;
using Application.Dtos;
using Application.Services.Interfaces;
using AutoMapper;
using UniverstyHousing.ViewModels;
using UniverstyHousing.ViewModels.AttendanceViewModels;
using UniverstyHousing.ViewModels.StudentViewModels;
using Microsoft.AspNetCore.Authorization;

namespace UniverstyHousing.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IMapper _mapper;

        public AdminController(IAdminService adminService, IMapper mapper)
        {
            _adminService = adminService;
            _mapper = mapper;
        }

        // ====== Students ======
        [HttpGet("GetAllStudents")]
        public async Task<ResponseViewModel<Pagination<StudentResponseViewModel>>> GetAllStudents([FromQuery] StudentSpecParamsViewModel vm)
        {
            var dto = _mapper.Map<StudentSpecParamsDto>(vm);
            var result = await _adminService.GetAllStudentsAsync(dto);

            var mappedStudents = _mapper.Map<IReadOnlyList<StudentResponseViewModel>>(result.Data.Data);

            var mappedPagination = new Pagination<StudentResponseViewModel>(
                result.Data.PageIndex,
                result.Data.PageSize,
                result.Data.Count,
                mappedStudents
            );

            return ResponseViewModel<Pagination<StudentResponseViewModel>>.Success(mappedPagination);
        }

        [HttpPost("AcceptStudents")]
        public async Task<ResponseViewModel<string>> AcceptStudents([FromBody] AcceptStudentsViewModel vm)
        {
            var dto = _mapper.Map<AcceptStudentsDto>(vm);
            var result = await _adminService.AcceptStudentsAsync(dto);

            if (!result.IsSuccess)
                return ResponseViewModel<string>.Fail(result.Message);

            return ResponseViewModel<string>.Success(result.Data);
        }

        [HttpDelete("UnacceptStudents")]
        public async Task<ResponseViewModel<string>> UnacceptStudents([FromBody] UnacceptStudentsViewModel vm)
        {
            var dto = _mapper.Map<UnacceptStudentsDto>(vm);
            var result = await _adminService.UnacceptStudentsAsync(dto);

            if (!result.IsSuccess)
                return ResponseViewModel<string>.Fail(result.Message);

            return ResponseViewModel<string>.Success(result.Data);
        }

        // ====== Rooms ======
        [HttpPost("AssignStudentsToRoom")]
        public async Task<ResponseViewModel<string>> AssignStudentsToRoom([FromBody] AssignStudentsToRoomViewModel vm)
        {
            var dto = _mapper.Map<AssignStudentsToRoomDto>(vm);
            var result = await _adminService.AssignStudentsToRoomAsync(dto);

            if (!result.IsSuccess)
                return ResponseViewModel<string>.Fail(result.Message);

            return ResponseViewModel<string>.Success(result.Data);
        }

        [HttpDelete("RemoveStudentsFromRoom")]
        public async Task<ResponseViewModel<string>> RemoveStudentsFromRoom([FromBody] RemoveStudentsFromRoomViewModel vm)
        {
            var dto = _mapper.Map<RemoveStudentsFromRoomDto>(vm);
            var result = await _adminService.RemoveStudentsFromRoomAsync(dto);

            if (!result.IsSuccess)
                return ResponseViewModel<string>.Fail(result.Message);

            return ResponseViewModel<string>.Success(result.Data);
        }

        [HttpGet("GetStudentsInRoom")]
        public async Task<ResponseViewModel<List<StudentInRoomViewModel>>> GetStudentsInRoom([FromQuery] string buildingName, [FromQuery] int roomNumber)
        {
            var result = await _adminService.GetStudentsInRoomAsync(buildingName, roomNumber);

            if (!result.IsSuccess)
                return ResponseViewModel<List<StudentInRoomViewModel>>.Fail(result.Message);

            var mapped = _mapper.Map<List<StudentInRoomViewModel>>(result.Data);
            return ResponseViewModel<List<StudentInRoomViewModel>>.Success(mapped);
        }

        // ====== Attendance ======
        [HttpGet("GetAttendanceStats")]
        public async Task<ResponseViewModel<AttendanceStatsViewModel>> GetAttendanceStats([FromQuery] AttendanceStatsSpecViewModel vm)
        {
            var dto = _mapper.Map<AttendanceStatsSpecDto>(vm);
            var result = await _adminService.GetAttendanceStatsAsync(dto);

            if (!result.IsSuccess)
                return ResponseViewModel<AttendanceStatsViewModel>.Fail(result.Message);

            var mapped = _mapper.Map<AttendanceStatsViewModel>(result.Data);
            return ResponseViewModel<AttendanceStatsViewModel>.Success(mapped);
        }
    }

}
