using System.ComponentModel.DataAnnotations;

namespace Proyecto.API.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Usuario { get; set; } = "";

        [Required]
        public string Contrasena { get; set; } = "";
    }
}
