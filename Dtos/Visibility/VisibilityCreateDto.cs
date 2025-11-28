using System.ComponentModel.DataAnnotations;

namespace PumaGram.Api.Dtos.Visibility
{
    public class VisibilityCreateDto 
    {
        [Display(Name = "Visibilidad")]
        [Range(1, 4, ErrorMessage = "La {0} debe tener valores estar entre {1} y {2}")]
        public string Visibility { get; set; }
        
    }
}