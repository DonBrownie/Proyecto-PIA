using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Proyecto.API.DTOs
{
    public class RegistroDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [MinLength(3, ErrorMessage = "El usuario debe tener al menos 3 caracteres.")]
        public string Usuario { get; set; } = "";

        [Required(ErrorMessage = "El correo es obligatorio.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Contrasena { get; set; } = "";
    }
}
