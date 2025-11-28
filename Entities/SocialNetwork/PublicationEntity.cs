using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PumaGram.Api.Entities.Visibility;

namespace PumaGram.Api.Entities.SocialNetwork
{
    public class PublicationEntity : BaseEntity
    {
        [Column()]
        public int PublicationTypeId { get; set; } //texto, foto, video, evento
        public string Content { get; set; }
        public string UrlMultimedia { get; set; }
        public Guid VisibilityId { get; set; }// publica, privado, solo para amigos, mejores amigos
        [ForeignKey("VisibilityId")]
        public virtual VisibilityEntity Visibility { get; set; }
        public int PublicationStateId { get; set; } // Activo, archivado, eliminado
        public string Slug { get; set; } //Rutas amigables 
    }
}