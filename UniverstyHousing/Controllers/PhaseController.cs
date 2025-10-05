using Application.Dtos.PhaseDtos;
using Application.Services.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniverstyHousing.ViewModels;
using UniverstyHousing.ViewModels.PhaseViewModels;

namespace UniverstyHousing.Controllers
{
    [Authorize(Policy = "AdminPolicy")]
    [ApiController]
    [Route("api/[controller]")]
    public class PhaseController : ControllerBase
    {
        private readonly IPhaseService _phaseService;
        private readonly IMapper _mapper;

        public PhaseController(IPhaseService phaseService, IMapper mapper)
        {
            _phaseService = phaseService;
            _mapper = mapper;
        }

        [HttpPost("SetRegistrationDates")]
        public async Task<ResponseViewModel<string>> SetRegistrationDates(SetRegistrationDatesViewModel vm)
        {
            var dto = _mapper.Map<SetRegistrationDatesDto>(vm);
            var serviceResponse = await _phaseService.SetRegistrationDatesAsync(dto);

            return serviceResponse.IsSuccess
                ? ResponseViewModel<string>.Success(serviceResponse.Message)
                : ResponseViewModel<string>.Fail(serviceResponse.Message);
        }

        //[HttpGet("GetAll")]
        //public async Task<ResponseViewModel<List<PhaseViewModel>>> GetAll()
        //{
        //    var serviceResponse = await _phaseService.GetAllPhasesAsync();

        //    if (!serviceResponse.IsSuccess)
        //        return ResponseViewModel<List<PhaseViewModel>>.Fail(serviceResponse.Message);

        //    var result = _mapper.Map<List<PhaseViewModel>>(serviceResponse.Data);
        //    return ResponseViewModel<List<PhaseViewModel>>.Success(result);
        //}

        [HttpGet("GetCurrent")]
        public async Task<ResponseViewModel<PhaseViewModel>> GetCurrent()
        {
            var serviceResponse = await _phaseService.GetCurrentPhaseAsync();

            if (!serviceResponse.IsSuccess)
                return ResponseViewModel<PhaseViewModel>.Fail(serviceResponse.Message);

            var result = _mapper.Map<PhaseViewModel>(serviceResponse.Data);
            return ResponseViewModel<PhaseViewModel>.Success(result);
        }
    }
}
