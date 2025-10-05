using Application.Dtos;
using Application.Dtos.BuildingDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IBuildingService
    {
        Task<ResponseDto<string>> AddNewBuildingAsync(CreateBuildingDto dto);
        Task<ResponseDto<DeleteBuildingsResultDto>> DeleteBuildingsAsync(DeleteBuildingsDto dto);
        Task<ResponseDto<List<BuildingDto>>> GetBuildingNamesAsync();
    }
}
