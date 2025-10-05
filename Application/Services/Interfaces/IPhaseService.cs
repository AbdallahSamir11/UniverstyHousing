using Application.Dtos.PhaseDtos;
using Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IPhaseService
    {
        Task<ResponseDto<string>> SetRegistrationDatesAsync(SetRegistrationDatesDto dto);

        Task<ResponseDto<List<PhaseDto>>> GetAllPhasesAsync();

        Task<ResponseDto<PhaseDto>> GetCurrentPhaseAsync();
    }
}
