using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_AguilarYelkin.Models
{
    public class Curso
    {
        [Key]
        public int IdCurso { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del curso.")]
        [StringLength(100)]
        [Display(Name = "Nombre del curso")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe indicar la cantidad de créditos.")]
        [Range(1, 10)]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; }

        [Required]
        [Display(Name = "Carrera")]
        public int IdCarrera { get; set; }

        [ForeignKey(nameof(IdCarrera))]
        public Carrera? Carrera { get; set; }

        [Required]
        [Display(Name = "Docente")]
        public int IdDocente { get; set; }

        [ForeignKey(nameof(IdDocente))]
        public Docente? Docente { get; set; }

        public ICollection<Matricula>? Matriculas { get; set; }
    }
}