namespace PumaGram.Api.Dtos.Publications
{
    public class PublicationDto
    {
        public Guid Id { get; set; }
        public int PublicationTypeId { get; set; } //texto, foto, video, evento
        public string Content { get; set; }
        public string UrlMultimedia { get; set; }
        public Guid VisibilityId { get; set; }// publica, privado, solo para amigos, mejores amigos
        public int PublicationStateId { get; set; } // Activo, archivado, eliminado
        public string Slug { get; set; } //Rutas amigables 
        
    }
}