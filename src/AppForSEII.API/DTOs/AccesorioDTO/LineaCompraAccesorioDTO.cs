using System;
using System.ComponentModel.DataAnnotations;

namespace AppForSEII.API.DTOs.AccesorioDTO;

public class LineaCompraAccesorioDTO
{
    public int Id { get; set; }

    public int AccesorioId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 1.")]
    public int Cantidad { get; set; }

    public decimal PrecioUnidad { get; set; }

    public decimal Subtotal { get; set; }

    public string AccesorioNombre { get; set; } = string.Empty;

    public LineaCompraAccesorioDTO()
    {
    }

    // Para el POST: el cliente indica el accesorio y la cantidad deseada
    public LineaCompraAccesorioDTO(int accesorioId, int cantidad)
    {
        AccesorioId = accesorioId;
        Cantidad = cantidad;
    }

    // Para el detalle de la compra (POST y GET Details)
    public LineaCompraAccesorioDTO(int id, int cantidad, decimal precioUnidad, decimal subtotal, string accesorioNombre, int accesorioId = 0)
    {
        Id = id;
        AccesorioId = accesorioId;
        Cantidad = cantidad;
        PrecioUnidad = precioUnidad;
        Subtotal = subtotal;
        AccesorioNombre = accesorioNombre;
    }

    public override bool Equals(object? obj)
    {
        return obj is LineaCompraAccesorioDTO dTO &&
               Id == dTO.Id &&
               AccesorioId == dTO.AccesorioId &&
               Cantidad == dTO.Cantidad &&
               PrecioUnidad == dTO.PrecioUnidad &&
               Subtotal == dTO.Subtotal &&
               AccesorioNombre == dTO.AccesorioNombre;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, AccesorioId, Cantidad, PrecioUnidad, Subtotal, AccesorioNombre);
    }
}
