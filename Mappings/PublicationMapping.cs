using Mapster;
using PumaGram.Api.Dtos.Publications;
using PumaGram.Api.Entities.SocialNetwork;

namespace PumaGram.Api.Mappings
{
    public class PublicationMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // Mapeo de PublicationCreateDto a PublicationEntity
            config.NewConfig<PublicationCreateDto, PublicationEntity>()
                .Map(dest => dest.Id, src => Guid.NewGuid())
                .Map(dest => dest.CreatedDate, src => DateTime.Now)
                .Ignore(dest => dest.UpdatedDate)
                .Ignore(dest => dest.CreatedById)
                .Ignore(dest => dest.UpdatedById);
            
            config.NewConfig<PublicationEntity, PublicationActionResponseDto>();


            // config.NewConfig<PublicationEntity, PublicationItemDto>()
            //     .Map(dest => dest.Id, src => src.Id)
            //     .Map(dest => dest.Content, src => src.Content)
            //     .Map(dest => dest.PublicationStateId, src => src.PublicationStateId)
            //     .Map(dest => dest.Slug, src => src.Slug)
            //     .Map(dest => dest.UrlMultimedia, src => src.UrlMultimedia);

             config.NewConfig<PublicationEntity, PublicationItemDto>();

            config.NewConfig<PublicationEditDto, PublicationEntity>()
                .Map(dest => dest.UpdatedDate, src => DateTime.Now)
                .Ignore(dest => dest.CreatedById)
                .Ignore(dest => dest.UpdatedById)
                .Ignore(dest => dest.Id);
        }
    }
}

//