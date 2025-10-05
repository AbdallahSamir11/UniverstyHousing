using Application.Dtos.AttendanceDtos;
using Application.Dtos.StudentDtos;
using Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ResponseDto<Pagination<StudentResponseDto>>> GetAllStudentsAsync(StudentSpecParamsDto dto);
        Task<ResponseDto<string>> AcceptStudentsAsync(AcceptStudentsDto dto);
        Task<ResponseDto<string>> UnacceptStudentsAsync(UnacceptStudentsDto dto);

        // Rooms
        Task<ResponseDto<string>> AssignStudentsToRoomAsync(AssignStudentsToRoomDto dto);
        Task<ResponseDto<string>> RemoveStudentsFromRoomAsync(RemoveStudentsFromRoomDto dto);
        Task<ResponseDto<List<StudentInRoomDto>>> GetStudentsInRoomAsync(string buildingName, int roomNumber);

        // Attendance
        Task<ResponseDto<AttendanceStatsDto>> GetAttendanceStatsAsync(AttendanceStatsSpecDto dto);
    }
}
