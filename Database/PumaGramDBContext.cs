using Microsoft.EntityFrameworkCore;
using PumaGram.Api.Entities.SocialNetwork;
using PumaGram.Api.Entities.Visibility;

namespace PumaGram.Api.Database
{
    public class PumaGramDBContext : DbContext
    {
        internal object Visibilities;

        public PumaGramDBContext(DbContextOptions options) : base(options)
        {

        }
        
        public DbSet<PublicationEntity> Publications { get; set; }

        public DbSet<VisibilityEntity> Visibilitys { get; set; }
        
    }
}