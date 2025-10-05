using Application.Dtos;
using Application.Dtos.PhaseDtos;
using Application.IRepositories;
using Application.Services.Interfaces;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Implementation
{
    public class PhaseService : IPhaseService
    {
        private readonly IPhaseRepository _phaseRepository;
        private readonly IMapper _mapper;

        public PhaseService(IPhaseRepository phaseRepository, IMapper mapper)
        {
            _phaseRepository = phaseRepository;
            _mapper = mapper;
        }

        public async Task<ResponseDto<string>> SetRegistrationDatesAsync(SetRegistrationDatesDto dto)
        {
            if (dto == null)
                return ResponseDto<string>.Fail("البيانات غير صالحة");

            if (dto.StartDate > dto.EndDate)
                return ResponseDto<string>.Fail("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            var existingPhase = await _phaseRepository.GetByNameAsync(dto.PhaseName);

            if (existingPhase == null)
            {
                var newPhase = _mapper.Map<Phase>(dto);
                await _phaseRepository.AddAsync(newPhase);
            }
            else
            {
                existingPhase.StartDate = dto.StartDate;
                existingPhase.EndDate = dto.EndDate;
                _phaseRepository.Update(existingPhase);
            }

            return ResponseDto<string>.Success("تم حفظ تفاصيل المرحلة بنجاح");
        }

        public async Task<ResponseDto<List<PhaseDto>>> GetAllPhasesAsync()
        {
            var phases = await _phaseRepository.GetAllAsync();
            var result = _mapper.Map<List<PhaseDto>>(phases);
            return ResponseDto<List<PhaseDto>>.Success(result);
        }

        public async Task<ResponseDto<PhaseDto>> GetCurrentPhaseAsync()
        {
            var allPhases = await _phaseRepository.GetAllAsync();
            var current = allPhases.FirstOrDefault(p => p.IsOpened);

            if (current == null)
                return ResponseDto<PhaseDto>.Fail("لا توجد مرحلة مفتوحة حاليًا");

            return ResponseDto<PhaseDto>.Success(_mapper.Map<PhaseDto>(current));
        }
    }
}
