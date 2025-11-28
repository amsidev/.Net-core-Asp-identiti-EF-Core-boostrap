using _03_pages_manual.Models.Validations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace _03_pages_manual.Models
{
    [Index(nameof(NC), IsUnique = true, Name = "idx_NC")]
    public class AlumnosModel : IValidatableObject
    {
        public int ID { get; set; }

        // NUMERO DE CONTROL
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Solo 8 numeros")]
        [Required(ErrorMessage = "El NC es obligatorio")]
        [NotNull]
        [RegularExpression(@"\d{8}$", ErrorMessage = "EL numero de control" +
            " debe contener exactamente 8 digitos numericos")]

        [Display(Name = "Numero de Control", Prompt = "8 Digitos numericos",
             Description = "El que te dieron en escolares")]
        public String NC { get; set; }



        // NOMBRE COMPLETO
        [Display(Name = "Nombre Completo", Prompt = "Nombre y Apellidos",
             Description = "El que te dieron en tu acta de nacimiento")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Minimo 3 caracteres, maximo 100")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [NotNull, DosPalabras, ConcurrencyCheck]
        public String Nombre { get; set; }

        public enum nombresGeneros
        {
            Masculino = 'H',
            Femenino = 'M',
            Sin_Especificar = 'X'
        }

        //GENERO
        [Display(Name = "Genero", Description = "Generos legales en México")]
        public nombresGeneros Genero { get; set; }

        //FECHA DE NACIMIENTO
        // > 1951 y <= Fecha actual - 17 anos
        [Display(Name = "Fecha de Nacimiento", Description = "Debes tener al menos 17 anos")]
        [DataType(DataType.Date, ErrorMessage = "Formato de fecha invalido")]
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        //  [DataType(dataType.Date,ErrorMessage =)]
        public DateTime FechaNacimiento { get; set; }

        //PROMEDIO

        // > 0.0 y <= 100.0
        [Display(Name = "Promedio", Prompt = "0.0 - 100.0", Description = "Tu promedio general")]
        [Required(ErrorMessage = "El promedio es obligatorio")]
        [Range(0.0, 100.0, ErrorMessage = "El promedio debe de estar entre 0.0 y 100.0")]
        [NotNull, ConcurrencyCheck]
        public float Promedio { get; set; }

        //TELEFONO

        // 12 caracteres, no nulo, no espacios vacios

        [Display(Name = "Teléfono", Prompt = "XXX-XXX-XXXX", Description = "Número de teléfono")]
        [RegularExpression(@"\d{3}-\d{3}-\d{4}$",
            ErrorMessage = "El telefono debe tener formato XXX-XXX-XXXX")]
        [DisplayFormat(ApplyFormatInEditMode = true, NullDisplayText = "Formato de telefono Invalido",
             DataFormatString = "{0:D3-D3-D4}")]
        [NotNull]
        [DataType(DataType.PhoneNumber, ErrorMessage = "Formato de telefono Invalido")]
        [StringLength(12, ErrorMessage = "12 caracteres maximo")]
        public string Telefono { get; set; }

        //CORREO

        [Display(Name = "Correo Electronico", Prompt = "user@correo.com", Description = "Correo valido del instituto")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Formato de correor incorrecto")]
        [StringLength(100, ErrorMessage = "100 Caracteres maximo")]
        [NotNull]
        public string Correo { get; set; }
        //public bool Inscrito { get; set; }

        [Display(Name="Deuda", Prompt = "$0.0", Description = "deuda de biblio, ins, etc")]
        [NotNull, DefaultValue(0.0f)]
        [DataType(DataType.Currency, ErrorMessage = "formato de moneda invalido")]
        [Column(TypeName = "Money"), ConcurrencyCheck]
        public float Deuda { get; set; }

        [DefaultValue(false)]
        public bool Borrado { get; set; }

        //Atributos de Relacion
        //LLaves Foraneas
        //Un alumno puede tener una carrera
        [Display(Name = "Carreras", Prompt = "Carrera acut", Description = "Selecciona una carrera valida")]

        public CarrerasModel? Carrera { get; set; }//que se llamen igual
        public int CarreraID { get; set; }

        //Atributos de control
        // toman estados de control que no se cambiaran
        public enum AlumnosEstados
        {
            Aspirante, Inscrito, Baja_Temporal, Baja_Definitiva, Egreesado, Titulado, No_Aceptado
        }
        
        [Display(Name = "Estado", Description = "Estado acutal con el instituto")]
        public AlumnosEstados Estado { get; set; }

        public string? OwnerID { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(this.FechaNacimiento >= DateTime.Now.AddDays(1))
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento no puede ser en el futuro");
            }
            if(this.Deuda >= 1000.0f)
            {
                yield return new ValidationResult(
                    "la deudda no puede ser mayor a 1000.0");
            }
        }
    }
}
