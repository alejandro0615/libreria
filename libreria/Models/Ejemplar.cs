using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Policy;
using System.Web;

namespace libreria.Models
{
    public class Ejemplar
    {
        [Key]

        public int EjemplarId {get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        [Index("IndexCodigo", IsUnique = true)]
        public string codigo {get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int cantidad { get; set; }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public bool disponible { get; set; }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int LibroId { get; set; } 
        public virtual Libro Libro { get; set; }
    }
}