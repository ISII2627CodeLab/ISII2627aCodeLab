using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.ApplicationUserDTOs.Impresoras3DDTOs
{
    public class ReservaDetailDTO
    {
        public ReservaDetailDTO(
            int id,
            DateTime fechaReserva,
            string nombreCliente,
            string apellidosCliente,
            string direccionFacturacion,
            decimal precioTotal,
            MetodoPago metodoPago,
            List<LineaReservaDTO> lineasReserva)
        {
            Id = id;
            FechaReserva = fechaReserva;
            NombreCliente = nombreCliente;
            ApellidosCliente = apellidosCliente;
            DireccionFacturacion = direccionFacturacion;
            PrecioTotal = precioTotal;
            MetodoPago = metodoPago;
            LineasReserva = lineasReserva;
        }

        public int Id { get; set; }
        public DateTime FechaReserva { get; set; }
        public string NombreCliente { get; set; }
        public string ApellidosCliente { get; set; }
        public string DireccionFacturacion { get; set; }
        public decimal PrecioTotal { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public List<LineaReservaDTO> LineasReserva { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is ReservaDetailDTO dto &&
                   Id == dto.Id &&
                   FechaReserva == dto.FechaReserva &&
                   NombreCliente == dto.NombreCliente &&
                   ApellidosCliente == dto.ApellidosCliente &&
                   DireccionFacturacion == dto.DireccionFacturacion &&
                   PrecioTotal == dto.PrecioTotal &&
                   MetodoPago == dto.MetodoPago &&
                   LineasReserva.SequenceEqual(dto.LineasReserva);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, FechaReserva, NombreCliente, ApellidosCliente, DireccionFacturacion, PrecioTotal, MetodoPago);
        }
    }
}