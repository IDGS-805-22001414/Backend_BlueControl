using System.ComponentModel.DataAnnotations;

namespace BlueControlAPI.Models
{
    public class MateriaPrima
    {
        [Key]
        public int IdMateriaPrima { get; set; }

        [Required]
        public string ?Nombre { get; set; }

        public string ?UnidadMedida { get; set; }

        public decimal? CostoUnitario { get; set; }

        public int Cantidad { get; set; } 
    }
}
