using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Publications;

namespace PumaGram.Api.Services.Publications
{

    public interface IPublicationService
    {
        Task<ResponseDto<PublicationDto>> GetOneByIdAsync(Guid id);
        // una interfaz es un contrato que todas la clases que hereden de esta la clase tiene que crear todo lo que se indique aqui.
        Task<ResponseDto<PublicationActionResponseDto>> CreateAsync(PublicationCreateDto dto);
        Task<ResponseDto<PublicationActionResponseDto>> EditAsync(Guid id, PublicationEditDto dto);
        Task<ResponseDto<PublicationActionResponseDto>> DeleteAsync(Guid id);
        Task<ResponseDto<PaginationDto<List<PublicationItemDto>>>> GetListAsync(string SearchTerm, int page = 1, int pageSize = 0);
    }
}