using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AguilarYelkin.ViewModels
{
    public class CursoViewModel
    {
        public int IdCurso { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del curso.")]
        [Display(Name = "Nombre del curso")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; }

        [Required]
        [Display(Name = "Carrera")]
        public int IdCarrera { get; set; }

        [Required]
        [Display(Name = "Docente")]
        public int IdDocente { get; set; }

        public IEnumerable<SelectListItem>? Carreras { get; set; }

        public IEnumerable<SelectListItem>? Docentes { get; set; }
    }
}