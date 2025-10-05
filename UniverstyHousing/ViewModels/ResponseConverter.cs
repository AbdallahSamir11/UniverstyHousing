using Application.Dtos;
using AutoMapper;

namespace UniverstyHousing.ViewModels
{


    public class ResponseConverter<TSource, TDestination> : ITypeConverter<ResponseDto<TSource>, ResponseViewModel<TDestination>>
    {
        private readonly IMapper _mapper;

        public ResponseConverter(IMapper mapper)
        {
            _mapper = mapper;
        }

        public ResponseViewModel<TDestination> Convert(ResponseDto<TSource> source, ResponseViewModel<TDestination> destination, ResolutionContext context)
        {
            if (!source.IsSuccess)
                return ResponseViewModel<TDestination>.Fail(source.Message);

            var mappedData = source.Data == null ? default! : _mapper.Map<TDestination>(source.Data);

            return ResponseViewModel<TDestination>.Success(mappedData);
        }
    }

}
