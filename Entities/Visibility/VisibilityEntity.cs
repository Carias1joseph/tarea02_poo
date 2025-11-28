using System.ComponentModel.DataAnnotations.Schema;
using PumaGram.Api.Entities.SocialNetwork;

namespace PumaGram.Api.Entities.Visibility
{
    public class VisibilityEntity : BaseEntity
    {
        [Column("description")]
        public string Description { get; set; }

        public virtual IEnumerable<PublicationEntity> Publications { get; set; }
 
    }
}