using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueControlAPI.Models
{
    public class ComprasProveedor
    {
        [Key]
        public int IdCompraProveedor { get; set; }

        [Required]
        [ForeignKey("Proveedor")]
        public int IdProveedor { get; set; }

        public decimal Total { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public string Estado { get; set; } = "Registrada"; 

      
        public string? MetodoPago { get; set; }

       
        public string? ComprobantePago { get; set; } 

        public Proveedor Proveedor { get; set; }

     
        public List<DetalleCompraProveedor> Detalles { get; set; } = new();
    }
}
