using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace libreria.Models
{
    public class Login
    {
        [Key]
        public  int LoginId { get; set; }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(12, MinimumLength = 7, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        [Index("IndexDocumento", IsUnique = true)]
        public string Documento { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        public string Nombres { get; set; }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "El campo {0} debe tener entre {2} y {1} caracteres")]
        public string Apellidos { get; set; }

        //lo dejamos como un atributo de solo lectura 
        public string FullName { get { return this.Nombres + " " + this.Apellidos; } }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres")]
        [DataType(DataType.EmailAddress)]
        [Index("IndexCorreo", IsUnique = true)]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(10,MinimumLength = 5, ErrorMessage = "El campo {0} debe tener {1} caracteres")]
        [Index("IndexUsuario", IsUnique = true)]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(8, MinimumLength = 6, ErrorMessage = "El campo {0} debe tener {1} caracteres")]
        [DataType(DataType.Password)]
        public string Pass { get; set; }


        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        public int Permiso { get; set; }

    }
}