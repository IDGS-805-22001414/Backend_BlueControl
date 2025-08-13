using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class Comentario
    {
        [Key]
        public int IdComentario { get; set; }

        public int IdCliente { get; set; }

        [Required]
        [StringLength(500)]
        public string Texto { get; set; }

        public int Puntaje { get; set; } 

        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? Respuesta { get; set; }
    }

}
