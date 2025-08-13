using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueControlAPI.Models
{
    public class MovimientoInventario
    {
        [Key]
        public int IdMovimiento { get; set; }

        [Required]
        [ForeignKey("MateriaPrima")]
        public int IdMateriaPrima { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string TipoMovimiento { get; set; } // Entrada / Salidas

        public int Cantidad { get; set; }

        public decimal CostoUnitario { get; set; }

        public decimal CostoPromedio { get; set; }

        public int StockFinal { get; set; }

        public MateriaPrima MateriaPrima { get; set; }
    }
}
