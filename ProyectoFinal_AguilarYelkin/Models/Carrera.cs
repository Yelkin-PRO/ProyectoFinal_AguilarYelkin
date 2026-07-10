using ProyectoFinal_AguilarYelkin.Models;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AguilarYelkin.Models
{
    public class Carrera
    {
        [Key]
        public int IdCarrera { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre de la carrera.")]
        [StringLength(100)]
        [Display(Name = "Nombre de la carrera")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [StringLength(250)]
        public string? Descripcion { get; set; }

        public ICollection<Curso>? Cursos { get; set; }

        public ICollection<Estudiante>? Estudiantes { get; set; }
    }
}