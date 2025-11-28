using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Visibility;

namespace PumaGram.Api.Services.Visibility
{
    public interface IVisibilityService
    {
        Task<ResponseDto<VisibilityDto>> GetOneByIdAsync(Guid id);
        Task<ResponseDto<VisibilityActionResponseDto>> CreateAsync(VisibilityCreateDto dto);
        Task<ResponseDto<VisibilityActionResponseDto>> EditAsync(Guid id, VisibilityEditDto dto);
        Task<ResponseDto<VisibilityActionResponseDto>> DeleteAsync(Guid id);
        Task<ResponseDto<PaginationDto<List<VisibilityItemDto>>>> GetListAsync(string SearchTerm, int page = 1, int pageSize = 0);


    }

    
}