using Application.Dtos;
using Application.IRepositories;
using AutoMapper;
using Domain.Entities.Students;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Services.Interfaces;
using Application.Dtos.StudentDtos;
using Microsoft.EntityFrameworkCore;
using Application.Dtos.AttendanceDtos;

namespace Application.Services.Implementation
{
    public class AdminService : IAdminService
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IRoomRepository _roomRepo;
        private readonly IBuildingRepository _buildingRepo;
        private readonly IAcceptedStudentRepository _acceptedStudentRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AdminService(
            IStudentRepository studentRepo,
            IRoomRepository roomRepo,
            IBuildingRepository buildingRepo,
            UserManager<ApplicationUser> userManager,
            IAcceptedStudentRepository acceptedStudentRepository,
            IMapper mapper)
        {
            _studentRepo = studentRepo;
            _roomRepo = roomRepo;
            _buildingRepo = buildingRepo;
            _userManager = userManager;
            _acceptedStudentRepository = acceptedStudentRepository;
            _mapper = mapper;
        }

        // ====== Students ======
        public async Task<ResponseDto<Pagination<StudentResponseDto>>> GetAllStudentsAsync(StudentSpecParamsDto dto)
        {
            var query = _studentRepo.GetStudentsWithIncludes();

            if (!string.IsNullOrEmpty(dto.Name))
            {
                var nameLower = dto.Name.ToLower();
                query = query.Where(s => s.FullName.ToLower().Contains(nameLower))
                             .OrderByDescending(s => s.FullName.ToLower().StartsWith(nameLower))
                             .ThenBy(s => s.FullName);
            }

            if (!string.IsNullOrEmpty(dto.College))
                query = query.Where(s => s.College == dto.College);

            if (!string.IsNullOrEmpty(dto.PlaceOfResidence))
                query = query.Where(s => s.PlaceOfResidence == dto.PlaceOfResidence);

            if (!string.IsNullOrEmpty(dto.AcademicYear))
                query = query.Where(s => s.AcademicYear == dto.AcademicYear);

            if (dto.IsAccepted.HasValue)
            {
                query = dto.IsAccepted.Value
                    ? query.Where(s => s.AcceptedStudent != null)
                    : query.Where(s => s.AcceptedStudent == null);
            }

            var totalCount = await query.CountAsync();

            var students = await query
                .Skip((dto.PageIndex - 1) * dto.Pagesize)
                .Take(dto.Pagesize)
                .ToListAsync();

            var dtos = _mapper.Map<IReadOnlyList<StudentResponseDto>>(students);

            return ResponseDto<Pagination<StudentResponseDto>>.Success(
                new Pagination<StudentResponseDto>(dto.PageIndex, dto.Pagesize, totalCount, dtos)
            );
        }

        public async Task<ResponseDto<string>> AcceptStudentsAsync(AcceptStudentsDto dto)
        {
            var students = await _studentRepo.GetStudentsByNationalIdsAsync(dto.NationalIds);

            if (!students.Any())
                return ResponseDto<string>.Fail("لم يتم العثور على أي طلاب");

            var studentIds = students.Select(s => s.Id).ToList();
            var alreadyAcceptedIds = await _studentRepo.GetAcceptedStudentIdsAsync(studentIds);

            var newToAccept = students.Where(s => !alreadyAcceptedIds.Contains(s.Id)).ToList();
            if (!newToAccept.Any())
                return ResponseDto<string>.Fail("كل الطلاب المحددين تم قبولهم مسبقًا");

            var adminName = dto.AdminName;

            var accepted = newToAccept.Select(s => new AcceptedStudent
            {
                StudentId = s.Id,
                AcceptanceDate = DateTime.UtcNow,
                AcceptedBy = adminName
            }).ToList();

            await _studentRepo.AddAcceptedStudentsAsync(accepted);

            foreach (var s in newToAccept)
            {
                if (s.User != null && !(await _userManager.IsInRoleAsync(s.User, "student")))
                    await _userManager.AddToRoleAsync(s.User, "student");
            }

            return ResponseDto<string>.Success($"تم قبول {accepted.Count} طالب بواسطة {adminName}");
        }

        public async Task<ResponseDto<string>> UnacceptStudentsAsync(UnacceptStudentsDto dto)
        {
            // جلب الطلاب حسب الـ NationalIds
            var students = await _studentRepo.GetStudentsByNationalIdsAsync(dto.NationalIds);

            if (!students.Any())
                return ResponseDto<string>.Fail("لم يتم العثور على أي طلاب");

            var studentIds = students.Select(s => s.Id).ToList();

            // جلب AcceptedStudent المرتبطين بالطلاب
            var acceptedStudents = await _acceptedStudentRepository.FindAsync(a => studentIds.Contains(a.StudentId));

            if (!acceptedStudents.Any())
                return ResponseDto<string>.Fail("لم يتم قبول أي من هؤلاء الطلاب");

            // إزالة AcceptedStudent من الريبو
            _acceptedStudentRepository.RemoveRange(acceptedStudents);

            // إزالة الـ Role "student" من الطلاب
            foreach (var s in students)
            {
                if (s.User != null && await _userManager.IsInRoleAsync(s.User, "student"))
                    await _userManager.RemoveFromRoleAsync(s.User, "student");
            }

            return ResponseDto<string>.Success($"تم إلغاء قبول {acceptedStudents.Count()} طالب بنجاح");
        }


        // ====== Rooms ======
        public async Task<ResponseDto<string>> AssignStudentsToRoomAsync(AssignStudentsToRoomDto dto)
        {
            var room = await _roomRepo.GetRoomsByBuildingNameAndNumbersAsync(dto.BuildingName, new List<int> { dto.RoomNumber });
            if (!room.Any())
                return ResponseDto<string>.Fail("الغرفة غير موجودة");

            var students = await _studentRepo.GetStudentsByNationalIdsAsync(dto.NationalIds);
            var accepted = students.Where(s => s.AcceptedStudent != null).ToList();

            var rejectedIds = dto.NationalIds.Except(accepted.Select(s => s.NationalIdOrPassportNumber)).ToList();
            if (rejectedIds.Any())
                return ResponseDto<string>.Fail($"بعض الطلبة غير مقبولين: {string.Join(", ", rejectedIds)}");

            var targetRoom = room.First();

            int available = targetRoom.RoomCapacity - targetRoom.Students.Count;
            if (accepted.Count > available)
                return ResponseDto<string>.Fail($"تم تجاوز سعة الغرفة. الأماكن المتاحة: {available}");

            foreach (var s in accepted)
                s.RoomId = targetRoom.Id;

            return ResponseDto<string>.Success("تم تسكين الطلاب بنجاح");
        }

        public async Task<ResponseDto<string>> RemoveStudentsFromRoomAsync(RemoveStudentsFromRoomDto dto)
        {
            var room = await _roomRepo.GetRoomsByBuildingNameAndNumbersAsync(dto.BuildingName, new List<int> { dto.RoomNumber });
            if (!room.Any())
                return ResponseDto<string>.Fail("الغرفة غير موجودة");

            var students = await _studentRepo.GetStudentsByNationalIdsAsync(dto.NationalIds);
            var inRoom = students.Where(s => s.RoomId == room.First().Id).ToList();

            var notInRoom = dto.NationalIds.Except(inRoom.Select(s => s.NationalIdOrPassportNumber)).ToList();
            if (notInRoom.Any())
                return ResponseDto<string>.Fail($"بعض الطلبة غير موجودين في الغرفة المحددة: {string.Join(", ", notInRoom)}");

            foreach (var s in inRoom)
                s.RoomId = null;

            return ResponseDto<string>.Success("تم حذف الطلاب من الغرفة بنجاح");
        }

        public async Task<ResponseDto<List<StudentInRoomDto>>> GetStudentsInRoomAsync(string buildingName, int roomNumber)
        {
            var rooms = await _roomRepo.GetRoomsByBuildingNameAndNumbersAsync(buildingName, new List<int> { roomNumber });
            if (!rooms.Any())
                return ResponseDto<List<StudentInRoomDto>>.Fail("هذه الغرفة غير موجودة");

            var room = rooms.First();
            var students = room.Students.Select(s => new StudentInRoomDto
            {
                FullName = s.FullName,
                NationalId = s.NationalIdOrPassportNumber,
                College = s.College
            }).ToList();

            return ResponseDto<List<StudentInRoomDto>>.Success(students);
        }

        // ====== Attendance ======
        public async Task<ResponseDto<AttendanceStatsDto>> GetAttendanceStatsAsync(AttendanceStatsSpecDto dto)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly periodStart;

            switch (dto.Period.ToLower())
            {
                case "weekly": periodStart = today.AddDays(-7); break;
                case "monthly": periodStart = today.AddMonths(-1); break;
                default: periodStart = today; break;
            }

            var studentsQuery = _studentRepo.GetStudentsWithIncludes()
                .Where(s => s.AcceptedStudent != null);

            if (!string.IsNullOrWhiteSpace(dto.BuildingName))
            {
                studentsQuery = studentsQuery.Where(s =>
                    s.Room != null && s.Room.Building != null &&
                    s.Room.Building.Name.ToLower() == dto.BuildingName.ToLower());
            }

            var students = await studentsQuery.ToListAsync();
            var total = students.Count;
            var absent = students.Count(s => s.StudentLeaves.Any(l => l.StartDate <= today && l.EndDate >= periodStart));
            var present = total - absent;

            return ResponseDto<AttendanceStatsDto>.Success(new AttendanceStatsDto
            {
                TotalStudents = total,
                PresentCount = present,
                AbsentCount = absent,
                BuildingName = dto.BuildingName ?? "كل المباني",
                Period = dto.Period
            });
        }
    }

}
