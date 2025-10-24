using System;
using System.ComponentModel.DataAnnotations;

namespace Laboratorio10.Models
{
    [MetadataType(typeof(EnrollmentMetadata))]
    public partial class Enrollment
    {
        // La propiedad IsDeleted ya existe en el modelo generado por Entity Framework
    }

    public class EnrollmentMetadata
    {
        [Display(Name = "Calificación")]
   [Range(0, 20, ErrorMessage = "La calificación debe estar entre 0 y 20")]
        public decimal? Grade { get; set; }

        [Required(ErrorMessage = "El curso es requerido")]
        [Display(Name = "Curso")]
        public int CourseID { get; set; }

        [Required(ErrorMessage = "El estudiante es requerido")]
        [Display(Name = "Estudiante")]
        public int StudentID { get; set; }
    }
}
