using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using PumaGram.Api.Constants;
using PumaGram.Api.Database;
using PumaGram.Api.Dtos.Common;
using PumaGram.Api.Dtos.Visibility;
using PumaGram.Api.Entities.Visibility;

namespace PumaGram.Api.Services.Visibility
{
    public class VisibilityService : IVisibilityService
    {
        private readonly PumaGramDBContext _context;
        private readonly IMapper _mapper;

        public int PAGE_SIZE { get; }
        public int PAGE_SIZE_LIMIT { get; }

        public VisibilityService(PumaGramDBContext context, IConfiguration configuration, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");

        }
        
        public async Task<ResponseDto<VisibilityActionResponseDto>> CreateAsync(VisibilityCreateDto dto)
        {
             var visibilityEntity = _mapper.Map<VisibilityEntity>(dto);

            // publicationEntity.Id = Guid.NewGuid();
            // publicationEntity.PublicationTypeId = dto.PublicationTypeId;
            // publicationEntity.Content = dto.Content;
            // publicationEntity.UrlMultimedia = dto.UrlMultimedia;
            // publicationEntity.VisibilityId = dto.VisibilityId;
            // publicationEntity.PublicationStateId = dto.PublicationStateId;
            // publicationEntity.Slug = dto.Slug;

            _context.Visibilitys.Add(visibilityEntity);
            await _context.SaveChangesAsync();

            return new ResponseDto<VisibilityActionResponseDto>
            {
                StatusCode = HttpStatusCodes.CREATED,
                Status = true,
                Message = "Registro Creado Correctamente",
                Data = _mapper.Map<VisibilityActionResponseDto>(visibilityEntity)
            };
        }

        public async Task<ResponseDto<VisibilityActionResponseDto>> DeleteAsync(Guid id)
        {
            var visibilityEntity = await _context.Visibilitys.FirstOrDefaultAsync(x => x.Id == id);

            if(visibilityEntity is null)
            {
                return new ResponseDto<VisibilityActionResponseDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Visibility not found"
                };
            }

            _context.Visibilitys.Remove(visibilityEntity);
            await  _context.SaveChangesAsync();

            return new ResponseDto<VisibilityActionResponseDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Visibility deleted successfully",
                Data = _mapper.Map<VisibilityActionResponseDto>(visibilityEntity)
            };
        }

        public async Task<ResponseDto<VisibilityActionResponseDto>> EditAsync(Guid id, VisibilityEditDto dto)
        {
            var visibilityEntity = await _context.Visibilitys.FirstOrDefaultAsync(x => x.Id == id);

            if (visibilityEntity is null)
            {
                return new ResponseDto<VisibilityActionResponseDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Registro no encontrado",
                };

            }

            _mapper.Map(dto, visibilityEntity);
            _context.Visibilitys.Update(visibilityEntity);

            await _context.SaveChangesAsync();
            return new ResponseDto<VisibilityActionResponseDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registro editado correctamente",
                Data  = _mapper.Map<VisibilityActionResponseDto>(visibilityEntity)

            };
        }

        public async Task<ResponseDto<PaginationDto<List<VisibilityItemDto>>>> GetListAsync(string SearchTerm, int page = 1, int pageSize = 0)
        {
             pageSize = pageSize == 0 ? PAGE_SIZE : pageSize;

            pageSize = pageSize > 100 ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<VisibilityEntity> visibilityQuery = _context.Visibilitys;

            // Agregar Los filtros de la tabla que sean necesarios
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                visibilityQuery = visibilityQuery.Where(x => x.Description.ToLower().Contains(SearchTerm));
            }

            int totalRows = await visibilityQuery.CountAsync();

            var publications = await visibilityQuery.OrderByDescending(x => x.CreatedDate)
            .Skip(startIndex)
            .Take(pageSize)
            .ProjectToType<VisibilityItemDto>()
            .ToListAsync();


            return new ResponseDto<PaginationDto<List<VisibilityItemDto>>>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registros obtenidos correctamente",
                Data = new PaginationDto<List<VisibilityItemDto>>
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

        public async Task<ResponseDto<VisibilityDto>> GetOneByIdAsync(Guid id)
        {
            var x = id.ToString().ToUpper();

            var visibilityEntity = await _context.Visibilitys.FirstOrDefaultAsync(x => x.Id == id);

            if (visibilityEntity is null)
            {
                return new ResponseDto<VisibilityDto>
                {
                    StatusCode = HttpStatusCodes.NOT_FOUND,
                    Status = false,
                    Message = "Registro no encontrado"
                };
            }

            return new ResponseDto<VisibilityDto>
            {
                StatusCode = HttpStatusCodes.OK,
                Status = true,
                Message = "Registro encontrado",
                Data = _mapper.Map<VisibilityDto>(visibilityEntity)
                

            };
        }
    }

}