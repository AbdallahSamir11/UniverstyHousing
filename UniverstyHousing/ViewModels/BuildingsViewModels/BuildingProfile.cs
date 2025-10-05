using Application.Dtos.BuildingDtos;
using Application.Dtos;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UniverstyHousing.ViewModels.BuildingsViewModels
{
    public class BuildingProfile : Profile
    {
        public BuildingProfile()
        {
            CreateMap<CreateBuildingViewModel, CreateBuildingDto>();
            CreateMap<DeleteBuildingsViewModel, DeleteBuildingsDto>();

            CreateMap<BuildingDto, BuildingViewModel>();

            CreateMap<DeleteBuildingsResultDto, DeleteBuildingsResultViewModel>();



            //// 🧩 Mapping بين ResponseDto<T> و ResponseViewModel<T>
            CreateMap(typeof(ResponseDto<>), typeof(ResponseViewModel<>))
                .ConvertUsing(typeof(ResponseConverter<,>));
        }
    }
}
