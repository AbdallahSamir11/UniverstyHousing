using Application.Dtos.PhaseDtos;
using AutoMapper;
using Domain.Entities;

namespace UniverstyHousing.ViewModels.PhaseViewModels
{
    public class PhaseProfile : Profile
    {
        public PhaseProfile()
        {
            CreateMap<DateTime, DateOnly>().ConvertUsing(src => DateOnly.FromDateTime(src));
            CreateMap<SetRegistrationDatesDto, Phase>().ReverseMap();
            CreateMap<PhaseDto, Phase>().ReverseMap();
            CreateMap<PhaseViewModel, PhaseDto>().ReverseMap();
            CreateMap<SetRegistrationDatesViewModel, SetRegistrationDatesDto>().ReverseMap();
        }
    }
}
