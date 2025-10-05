using Application.Dtos.BuildingDtos;
using Application.Dtos;
using Application.IRepositories;
using Application.Services.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace Application.Services.Implementation
{
    public class BuildingService : IBuildingService
    {
        private readonly IBuildingRepository _buildingRepository;
        private readonly IMapper _mapper;

        public BuildingService(IBuildingRepository buildingRepository, IMapper mapper)
        {
            _buildingRepository = buildingRepository;
            _mapper = mapper;
        }


        public async Task<ResponseDto<string>> AddNewBuildingAsync(CreateBuildingDto dto)
        {
            if (dto.BuildingNames == null || !dto.BuildingNames.Any())
                return ResponseDto<string>.Fail("قائمة أسماء المباني لا يمكن أن تكون فارغة.");

            if (dto.BuildingNames.Any(string.IsNullOrWhiteSpace))
                return ResponseDto<string>.Fail("يرجى التأكد من إدخال أسماء مباني صالحة غير فارغة.");

            var existingBuildings = await _buildingRepository
                .GetBuildingsByNames(dto.BuildingNames);

            if (existingBuildings.Any())
            {
                var existingNames = string.Join("، ", existingBuildings.Select(b => b.Name));
                return ResponseDto<string>.Fail( $"المباني التالية موجودة بالفعل: {existingNames}");
            }

            var newBuildings = dto.BuildingNames.Select(name => new Building { Name = name }).ToList();

            await _buildingRepository.AddRangeAsync(newBuildings);

            return ResponseDto<string>.Success("تمت إضافة المباني بنجاح.");
        }


        public async Task<ResponseDto<DeleteBuildingsResultDto>> DeleteBuildingsAsync(DeleteBuildingsDto dto)
        {
            if (dto.BuildingNames == null || !dto.BuildingNames.Any())
                return ResponseDto<DeleteBuildingsResultDto>.Fail( "قائمة المباني لا يمكن أن تكون فارغة.");

            var buildings = await _buildingRepository.GetBuildingsWithRoomsAndStudents(dto.BuildingNames);

            var notFoundBuildings = dto.BuildingNames.Except(buildings.Select(b => b.Name)).ToList();

            var buildingsWithStudents = new List<string>();
            var buildingsToDelete = new List<Building>();

            foreach (var building in buildings)
            {
                bool hasStudents = building.Rooms.Any(r => r.Students != null && r.Students.Any());

                if (hasStudents)
                    buildingsWithStudents.Add(building.Name);
                else
                    buildingsToDelete.Add(building);
            }

            if (buildingsToDelete.Any())
                 _buildingRepository.RemoveRange(buildingsToDelete);

            var result = new DeleteBuildingsResultDto
            {
                DeletedBuildings = buildingsToDelete.Select(b => b.Name).ToList(),
                FailedToDelete = buildingsWithStudents,
                NotFoundBuildings = notFoundBuildings
            };

            return ResponseDto<DeleteBuildingsResultDto>.Success(result);
        }


        public async Task<ResponseDto<List<BuildingDto>>> GetBuildingNamesAsync()
        {
            var names = await _buildingRepository.GetBuildingNames();

            var result = names.Select(n => new BuildingDto { Name = n }).ToList();

            return ResponseDto<List<BuildingDto>>.Success(result);
        }
    }


}
