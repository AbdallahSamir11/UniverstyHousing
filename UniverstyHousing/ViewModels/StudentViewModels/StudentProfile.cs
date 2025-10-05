using Application.Dtos;
using Application.Dtos.AttendanceDtos;
using Application.Dtos.StudentDtos;
using AutoMapper;
using UniverstyHousing.ViewModels.AttendanceViewModels;

namespace UniverstyHousing.ViewModels.StudentViewModels
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<StudentSpecParamsViewModel, StudentSpecParamsDto>();
            CreateMap<StudentResponseDto, StudentResponseViewModel>();

            CreateMap<AcceptStudentsViewModel, AcceptStudentsDto>();
            CreateMap<UnacceptStudentsViewModel, UnacceptStudentsDto>();

            // ====== Room ======
            CreateMap<AssignStudentsToRoomViewModel, AssignStudentsToRoomDto>();
            CreateMap<RemoveStudentsFromRoomViewModel, RemoveStudentsFromRoomDto>();
            CreateMap<StudentInRoomDto, StudentInRoomViewModel>();

            // ====== Attendance ======
            CreateMap<AttendanceStatsSpecViewModel, AttendanceStatsSpecDto>();
            CreateMap<AttendanceStatsDto, AttendanceStatsViewModel>();

            
        }
    }
}
