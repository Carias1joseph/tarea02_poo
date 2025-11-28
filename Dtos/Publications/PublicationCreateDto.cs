using System.ComponentModel.DataAnnotations;

namespace PumaGram.Api.Dtos.Publications
{
    public class PublicationCreateDto
    {
       
        [Display(Name = "Tipo de Publicacion")]
        [Range(1, 4, ErrorMessage = "El {0} debe tener valores entre {1} y {2}")]
        public int PublicationTypeId { get; set; }


        [Display(Name = "Contenido")]
        [Required(ErrorMessage = "El {0} es obligatorio.")]
        [StringLength(3000, ErrorMessage = "E; {0} no permite mas de {1} caracteres")]
        public string Content { get; set; }
        [Display(Name = "URL Multimedia")]
        [Url(ErrorMessage = "La {0} no tiene un formato valido.")]
        public string UrlMultimedia { get; set; }

        [Display(Name = "Visible para")]
        [Range(1, 4, ErrorMessage = "El campo {0} debe tener valores entre {1} y {2}")]
        public Guid VisibilityId { get; set; }

        [Display(Name = "Estado")]
        [Range(1, 3, ErrorMessage = "El {0} debe tener valores entre {1} y {2}")]
        public int PublicationStateId { get; set; }

        [Display(Name = "Ruta amigable")]
        [Required(ErrorMessage = "La {0} es requerido")]
        public string Slug { get; set; }
    }
}