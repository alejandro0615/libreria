using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace libreria.Models
{
    public class LoginView
    {
        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(10, MinimumLength = 5, ErrorMessage = "El campo {0} debe tener {1} caracteres")]
        [Index("IndexUsuario", IsUnique = true)]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(8, MinimumLength = 6, ErrorMessage = "El campo {0} debe tener {1} caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Pass { get; set; }
    }
}