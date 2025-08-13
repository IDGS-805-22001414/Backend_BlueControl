using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BlueControlAPI.Models
{
    public class DetalleCompraProveedor
    {
        [Key]
        public int IdDetalleCompra { get; set; }

        [Required]
        [ForeignKey("CompraProveedor")]
        public int IdCompraProveedor { get; set; }

        [Required]
        [ForeignKey("MateriaPrima")]
        public int IdMateriaPrima { get; set; }

        [Required]
        public int Cantidad { get; set; }

        // Nueva propiedad para validar recepción
        public int CantidadRecibida { get; set; } = 0;

        [Required]
        public decimal CostoUnitario { get; set; }

        [NotMapped] // No se guarda en BD, se calcula automáticamente
        public decimal Subtotal => Cantidad * CostoUnitario;

        [JsonIgnore] // Para evitar referencias cíclicas al devolver JSON
        public ComprasProveedor CompraProveedor { get; set; }

        public MateriaPrima MateriaPrima { get; set; }
    }
}
