using Application.Dtos.BuildingDtos;
using Application.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniverstyHousing.ViewModels;
using UniverstyHousing.ViewModels.BuildingsViewModels;

namespace UniverstyHousing.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    [ApiController]
    [Route("api/[controller]")]
    public class BuildingController : ControllerBase
    {
        private readonly IBuildingService _buildingService;
        private readonly IMapper _mapper;

        public BuildingController(IBuildingService buildingService, IMapper mapper)
        {
            _buildingService = buildingService;
            _mapper = mapper;
        }

        [HttpPost("AddNewBuilding")]
        public async Task<ResponseViewModel<string>> AddNewBuilding([FromBody] CreateBuildingViewModel vm)
        {
            var dto = _mapper.Map<CreateBuildingDto>(vm);
            var result = await _buildingService.AddNewBuildingAsync(dto);
            return _mapper.Map<ResponseViewModel<string>>(result);
        }

        [HttpDelete("DeleteBuildings")]
        public async Task<ResponseViewModel<DeleteBuildingsResultViewModel>> DeleteBuildings([FromBody] DeleteBuildingsViewModel vm)
        {
            var dto = _mapper.Map<DeleteBuildingsDto>(vm);
            var result = await _buildingService.DeleteBuildingsAsync(dto);
            return _mapper.Map<ResponseViewModel<DeleteBuildingsResultViewModel>>(result);
        }

        [HttpGet("GetBuildingNames")]
        public async Task<ResponseViewModel<List<BuildingViewModel>>> GetBuildingNames()
        {
            var result = await _buildingService.GetBuildingNamesAsync();
            return _mapper.Map<ResponseViewModel<List<BuildingViewModel>>>(result);
        }
    }




}
