using System;
using System.ComponentModel.DataAnnotations;

namespace Laboratorio10.Models
{
    [MetadataType(typeof(CourseMetadata))]
    public partial class Course
    {
        // La propiedad IsDeleted ya existe en el modelo generado por Entity Framework
    }

    public class CourseMetadata
    {
        [Required(ErrorMessage = "El título es requerido")]
      [StringLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres")]
        [Display(Name = "Título del Curso")]
        public string Title { get; set; }

        [Range(0, 10, ErrorMessage = "Los créditos deben estar entre 0 y 10")]
        [Display(Name = "Créditos")]
      public int? Credits { get; set; }
    }
}
