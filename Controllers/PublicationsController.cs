using Microsoft.AspNetCore.Mvc;
using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Publications;
using PumaGram.Api.Services.Publications;

namespace PumaGram.Api.Controllers
{
    [ApiController]
    [Route("api/publications")]
    public class PublicationsController : ControllerBase
    {
        private readonly IPublicationService _publicationService; //El _ eS PARA DECIR QUE ES UNA BARIABEL GLOBAL
        public PublicationsController(IPublicationService publicationService)
        {
            _publicationService = publicationService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<List<PublicationItemDto>>>> GetPaginationList(string searchTerm, int page = 1, int pageSize = 0)
        {
            var response = await _publicationService.GetListAsync(searchTerm, page, pageSize);

            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data
            });
        }
        [HttpPost]
        public async Task<ActionResult<ResponseDto<PublicationActionResponseDto>>> Post(PublicationCreateDto dto)
        {
            var response = await _publicationService.CreateAsync(dto);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<PublicationDto>>> GetOne(Guid id)
        {
            var response = await _publicationService.GetOneByIdAsync(id);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<PublicationActionResponseDto>>> Edit(Guid id, PublicationEditDto dto)
        {
            var response = await _publicationService.EditAsync(id, dto);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });
        }
            
        
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<PublicationActionResponseDto>>> Delete(Guid id)
        {
            var response = await _publicationService.DeleteAsync(id);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });

        }

    }


}