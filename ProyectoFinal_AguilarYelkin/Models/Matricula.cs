using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_AguilarYelkin.Models
{
    public class Matricula
    {
        [Key]
        public int IdMatricula { get; set; }

        [Required]
        [Display(Name = "Estudiante")]
        public int IdEstudiante { get; set; }

        [ForeignKey("IdEstudiante")]
        public Estudiante? Estudiante { get; set; }

        [Required]
        [Display(Name = "Curso")]
        public int IdCurso { get; set; }

        [ForeignKey("IdCurso")]
        public Curso? Curso { get; set; }

        [Display(Name = "Fecha de matrícula")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Activa";
    }
}