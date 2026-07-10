using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AguilarYelkin.Models
{
    public class Docente
    {
        [Key]
        public int IdDocente { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre.")]
        [StringLength(60)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar el apellido.")]
        [StringLength(60)]
        [Display(Name = "Apellido")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar el correo electrónico.")]
        [EmailAddress]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Display(Name = "Especialidad")]
        [StringLength(100)]
        public string? Especialidad { get; set; }

        public ICollection<Curso>? Cursos { get; set; }
    }
}