using System.Net;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PumaGram.Api.Constants;
using PumaGram.Api.Database;
using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Publications;
using PumaGram.Api.Entities.SocialNetwork;

namespace PumaGram.Api.Services.Publications
{
    public class PublicationService : IPublicationService
    {
        private readonly PumaGramDBContext _context;
        private readonly IMapper _mapper;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public PublicationService(PumaGramDBContext context, IConfiguration configuration, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");

        }

        public async Task<ResponseDto<PaginationDto<List<PublicationItemDto>>>> GetListAsync(string searchTerm, int page = 1, int pageSize = 0)
        {

            pageSize = pageSize == 0 ? PAGE_SIZE : pageSize;

            pageSize = pageSize > 100 ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<PublicationEntity> publicationQuery = _context.Publications;

            // Agregar Los filtros de la tabla que sean necesarios
            if (!string.IsNullOrEmpty(searchTerm))
            {
                publicationQuery = publicationQuery.Where(x => x.Content.ToLower().Contains(searchTerm));
            }

            int totalRows = await publicationQuery.CountAsync();

            var publications = await publicationQuery.OrderByDescending(x => x.CreatedDate)
            .Skip(startIndex)
            .Take(pageSize)
            .ProjectToType<PublicationItemDto>()
            .ToListAsync();


            return new ResponseDto<PaginationDto<List<PublicationItemDto>>>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registros obtenidos correctamente",
                Data = new PaginationDto<List<PublicationItemDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalRows,
                    HasNextPage = startIndex + pageSize < PAGE_SIZE_LIMIT && page < (int)Math.Ceiling((double)totalRows / pageSize),
                    HasPreviousPage = page > 1,
                    TotalPages = (int)Math.Ceiling((double)totalRows / pageSize),
                    Items = publications
                }

            };
        }

        public async Task<ResponseDto<PublicationDto>> GetOneByIdAsync(Guid id)
        {
            var x = id.ToString().ToUpper();

            var publicationEntity = await _context.Publications.FirstOrDefaultAsync(x => x.Id == id);

            if (publicationEntity is null)
            {
                return new ResponseDto<PublicationDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Registro no encontrado"
                };
            }

            return new ResponseDto<PublicationDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registro encontrado",
                Data = _mapper.Map<PublicationDto>(publicationEntity)
                

            };
        }


        public async Task<ResponseDto<PublicationActionResponseDto>> CreateAsync(PublicationCreateDto dto)
        {
            // var publicationEntity = new PublicationEntity();
            var publicationEntity = _mapper.Map<PublicationEntity>(dto);

            // publicationEntity.Id = Guid.NewGuid();
            // publicationEntity.PublicationTypeId = dto.PublicationTypeId;
            // publicationEntity.Content = dto.Content;
            // publicationEntity.UrlMultimedia = dto.UrlMultimedia;
            // publicationEntity.VisibilityId = dto.VisibilityId;
            // publicationEntity.PublicationStateId = dto.PublicationStateId;
            // publicationEntity.Slug = dto.Slug;

            _context.Publications.Add(publicationEntity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PublicationActionResponseDto>
            {
                StatusCode = HttpStatusCodes.CREATED,
                Status = true,
                Message = "Registro Creado Correctamente",
                Data = _mapper.Map<PublicationActionResponseDto>(publicationEntity)
            };
        }

        public async Task<ResponseDto<PublicationActionResponseDto>> EditAsync(Guid id, PublicationEditDto dto)
        {
            var publicationEntity = await _context.Publications.FirstOrDefaultAsync(x => x.Id == id);

            if (publicationEntity is null)
            {
                return new ResponseDto<PublicationActionResponseDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Registro no encontrado",
                };
            }

            // publicationEntity.PublicationTypeId = dto.PublicationTypeId;
            // publicationEntity.Content = dto.Content;
            // publicationEntity.UrlMultimedia = dto.UrlMultimedia;
            // publicationEntity.VisibilityId = dto.VisibilityId;
            // publicationEntity.PublicationStateId = dto.PublicationStateId;
            // publicationEntity.Slug = dto.Slug;

            _mapper.Map(dto, publicationEntity);
            _context.Publications.Update(publicationEntity);

            await _context.SaveChangesAsync();
            return new ResponseDto<PublicationActionResponseDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registro editado correctamente",
                Data = _mapper.Map<PublicationActionResponseDto>(publicationEntity)
            };
        }

        public async Task<ResponseDto<PublicationActionResponseDto>> DeleteAsync(Guid id)
        {
            // Busca en la Base de Datos
            var publicationEntity = await _context.Publications.FirstOrDefaultAsync(x => x.Id == id);

            if (publicationEntity is null)
            {
                return new ResponseDto<PublicationActionResponseDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Registro no encontrado",
                };
            }

            _context.Publications.Remove(publicationEntity);
            await _context.SaveChangesAsync();

            return new ResponseDto<PublicationActionResponseDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registro eliminado correctamente",
                Data = _mapper.Map<PublicationActionResponseDto>(publicationEntity)
            };
        }
    }
}