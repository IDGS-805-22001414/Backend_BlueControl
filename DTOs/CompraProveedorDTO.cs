using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BlueControlWeb.DTOs
{
    public class CompraProveedorDTO
    {
        [Required]
        public int IdProveedor { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "La compra debe tener al menos un detalle.")]
        public List<DetalleCompraDTO> Detalles { get; set; }
    }

    public class DetalleCompraDTO
    {
        [Required]
        public int IdMateriaPrima { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        public decimal CostoUnitario { get; set; }
    }

    // DTO para pagar compra
    public class PagoCompraDTO
    {
        [Required]
        public string MetodoPago { get; set; }

        public string ComprobantePago { get; set; }
    }

    // DTO para detalle de recepción
    public class DetalleRecepcionDTO
    {
        [Required]
        public int IdDetalleCompra { get; set; }

        [Required]
        public int CantidadRecibida { get; set; }
    }

    // DTO para recibir compra
    public class RecepcionCompraDTO
    {
        [Required]
        [MinLength(1, ErrorMessage = "Debe especificar al menos un detalle para recepción.")]
        public List<DetalleRecepcionDTO> Detalles { get; set; }
    }
}
