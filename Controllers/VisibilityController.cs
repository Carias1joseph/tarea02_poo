using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Visibility;
using PumaGram.Api.Services.Visibility;

namespace PumaGram.Api.Controllers
{
    [ApiController]
    [Route("api/visibility")]
    public class VisibilityController : ControllerBase
    {
        private readonly IVisibilityService _visibilityService; //El _ eS PARA DECIR QUE ES UNA BARIABEL GLOBAL
        public VisibilityController(IVisibilityService publicationService)
        {
            _visibilityService = publicationService;
        }

    [HttpGet]
        public async Task<ActionResult<ResponseDto<List<VisibilityItemDto>>>> GetPaginationList(string searchTerm, int page = 1, int pageSize = 0)
        {
            var response = await _visibilityService.GetListAsync(searchTerm, page, pageSize);

            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data
            });
        }
        [HttpPost]
        public async Task<ActionResult<ResponseDto<VisibilityActionResponseDto>>> Post(VisibilityCreateDto dto)
        {
            var response = await _visibilityService.CreateAsync(dto);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<VisibilityDto>>> GetOne(Guid id)
        {
            var response = await _visibilityService.GetOneByIdAsync(id);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<VisibilityActionResponseDto>>> Edit(Guid id, VisibilityEditDto dto)
        {
            var response = await _visibilityService.EditAsync(id, dto);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });
        }
            
        
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<VisibilityActionResponseDto>>> Delete(Guid id)
        {
            var response = await _visibilityService.DeleteAsync(id);
            return StatusCode(response.StatusCode, new
            {
                response.Status,
                response.Message,
                response.Data,
            });

        }

    }
}