namespace PumaGram.Api.Dtos.Publications
{
    public class PublicationItemDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public string UrlMultimedia { get; set; }
        public int PublicationStateId { get; set; } // Activo, archivado, eliminado
        public string Slug { get; set; } //Rutas amigables 

    }
}