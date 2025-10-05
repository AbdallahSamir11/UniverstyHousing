using Application.Dtos;
using Application.Dtos.RoomDtos;
using Application.IRepositories;
using Application.Services.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Services.Implementation
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IBuildingRepository _buildingRepository;

        public RoomService(IRoomRepository roomRepository, IBuildingRepository buildingRepository)
        {
            _roomRepository = roomRepository;
            _buildingRepository = buildingRepository;
        }

        public async Task<ResponseDto<string>> AddNewRoomAsync(RoomDto dto)
        {
            if (!dto.RoomNumbers.Any())
                return ResponseDto<string>.Fail("قائمة الغرف لا يمكن أن تكون فارغة.");

            if (dto.RoomNumbers.Any(r => r <= 0))
                return ResponseDto<string>.Fail("رقم الغرفة يجب أن يكون أكبر من صفر.");

            if (dto.Capacity <= 0)
                return ResponseDto<string>.Fail("سعة الغرفة يجب أن تكون أكبر من صفر.");

            var duplicateNumbers = dto.RoomNumbers
                .GroupBy(r => r)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateNumbers.Any())
                return ResponseDto<string>.Fail($"أرقام الغرف التالية مكررة داخل الطلب: {string.Join(", ", duplicateNumbers)}.");

            var building = (await _buildingRepository.FindAsync(b => b.Name == dto.BuildingName)).FirstOrDefault();
            if (building == null)
                return ResponseDto<string>.Fail($"المبنى '{dto.BuildingName}' غير موجود.");

            // الغرف الموجودة في المبنى بنفس الأرقام
            var existingRooms = await _roomRepository.GetRoomsByBuildingAndNumbersAsync(building.Id, dto.RoomNumbers);
            var existingNumbers = existingRooms.Select(r => r.RoomNumber).ToHashSet();

            // تحديث السعة للغرف الموجودة
            foreach (var room in existingRooms)
                room.RoomCapacity = dto.Capacity;

            // إنشاء الغرف الجديدة فقط
            var newRooms = dto.RoomNumbers
                .Where(num => !existingNumbers.Contains(num))
                .Select(num => new Room
                {
                    RoomNumber = num,
                    RoomCapacity = dto.Capacity,
                    BuildingId = building.Id
                }).ToList();

            if (newRooms.Any())
                await _roomRepository.AddRangeAsync(newRooms);

            return ResponseDto<string>.Success("تم تحديث السعة للغرف الموجودة وإضافة الغرف الجديدة بنجاح.");
        }

        public async Task<ResponseDto<string>> DeleteRoomsAsync(DeleteRoomsDto dto)
        {
            if (!dto.RoomNumbers.Any())
                return ResponseDto<string>.Fail("قائمة الغرف لا يمكن أن تكون فارغة.");

            var building = (await _buildingRepository.FindAsync(b => b.Name == dto.BuildingName)).FirstOrDefault();
            if (building == null)
                return ResponseDto<string>.Fail($"المبنى '{dto.BuildingName}' غير موجود.");

            var rooms = await _roomRepository.GetRoomsByBuildingAndNumbersAsync(building.Id, dto.RoomNumbers);
            var existingNumbers = rooms.Select(r => r.RoomNumber).ToHashSet();
            var notFoundRooms = dto.RoomNumbers.Except(existingNumbers).ToList();

            var failedToDelete = new List<string>();
            var roomsToDelete = new List<Room>();

            foreach (var room in rooms)
            {
                if (await _roomRepository.HasStudentsInRoomAsync(room.Id))
                    failedToDelete.Add($"الغرفة {room.RoomNumber} تحتوي على طلاب");
                else
                    roomsToDelete.Add(room);
            }

            if (roomsToDelete.Any())
                _roomRepository.RemoveRange(roomsToDelete);

            string msg = $"تم حذف {roomsToDelete.Count} غرفة بنجاح.";
            if (failedToDelete.Any())
                msg += $" الغرف التالية لم تُحذف: {string.Join(", ", failedToDelete)}.";
            if (notFoundRooms.Any())
                msg += $" الغرف غير الموجودة: {string.Join(", ", notFoundRooms)}.";

            return ResponseDto<string>.Success(msg);
        }

        public async Task<ResponseDto<List<RoomDto>>> GetRoomsAsync(string? buildingName, int? floor)
        {
            if (floor.HasValue && (floor.Value < 0 || floor.Value > 6))
                return ResponseDto<List<RoomDto>>.Fail("رقم الدور يجب أن يكون بين 0 و 6.");

            List<Room> rooms;
            if (!string.IsNullOrWhiteSpace(buildingName))
            {
                rooms = await _roomRepository.GetRoomsByBuildingNameAsync(buildingName);
                if (!rooms.Any())
                    return ResponseDto<List<RoomDto>>.Fail($"المبنى '{buildingName}' غير موجود أو لا يحتوي على غرف.");
            }
            else
            {
                rooms = (await _roomRepository.GetAllAsync()).ToList();
            }

            if (floor.HasValue)
            {
                int start = floor.Value * 100;
                int end = start + 99;
                rooms = rooms.Where(r => r.RoomNumber > start && r.RoomNumber <= end).ToList();
            }

            if (!rooms.Any())
                return ResponseDto<List<RoomDto>>.Fail("لا توجد غرف متاحة.");

            var result = rooms.Select(r => new RoomDto
            {
                BuildingName = r.Building.Name,
                RoomNumbers = new List<int> { r.RoomNumber },
                Capacity = r.RoomCapacity
            }).ToList();

            return ResponseDto<List<RoomDto>>.Success(result);
        }
    }

}
