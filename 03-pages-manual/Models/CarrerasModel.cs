namespace _03_pages_manual.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

    public class CarrerasModel
    {

        public int ID { get; set; }

        [Display(Name = "Carrera", Prompt = "Ing o Lic", Description = "El nombre de la carrera")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Minimo 3 caracteres, maximo 100")]
        [Required(ErrorMessage = "El nombre de la carrera es obligatorio")]
        [NotNull]
        public string Carrera { get; set; }

        [DefaultValue(false)]
        public bool Borrado { get; set; }

        //Ralacion uno a muchos
        //Una carrera puede tener muchos alumnos

        public List<AlumnosModel> Alumnos { get; set; }

    }


