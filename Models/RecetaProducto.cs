using BlueControlAPI.Models;
using System.ComponentModel.DataAnnotations;

public class RecetaProducto
{
    [Key]
    public int IdReceta { get; set; }

    [Required]
    public int IdProducto { get; set; }
    public Producto Producto { get; set; }

    [Required]
    public int IdMateriaPrima { get; set; }
    public MateriaPrima MateriaPrima { get; set; }

    [Required]
    public decimal Cantidad { get; set; }

    [Required]
    public string UnidadMedida { get; set; }

    [Required]
    public string NombreMateriaPrima { get; set; }

}
