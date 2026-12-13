using AppForSEII.Web.API;

namespace AppForSEII.Web;

public class ReservaStateContainer
{
    public ReservaDTO Reserva { get; private set; } = new()
    {
        LineasReserva = new List<LineaReservaDTO>()
    };

    // Mensaje que una página deja para que lo muestre la siguiente (p. ej. AF 7.4)
    public string? MensajeError { get; set; }

    public double PrecioTotal => Reserva.LineasReserva.Sum(l => l.PrecioSubtotal);

    public void AddImpresoraToReserva(SelectImpresora3DDTO impresora, TiempoReserva tiempo = TiempoReserva.UnaHora)
    {
        if (!Reserva.LineasReserva.Any(l => l.Impresora3DId == impresora.Id))
        {
            var linea = new LineaReservaDTO
            {
                Impresora3DId = impresora.Id,
                NombreImpresora = impresora.Nombre,
                Modelo = impresora.Modelo,
                Tipo = impresora.Tipo.ToString(),
                Descripcion = impresora.Descripcion,
                TiempoReserva = tiempo,
                PrecioKWh = impresora.PrecioKilovatioHora,
                PrecioReserva = impresora.PrecioReserva,
                PrecioSubtotal = CalcularSubtotal(impresora.PrecioReserva, tiempo)
            };

            Reserva.LineasReserva.Add(linea);
        }
    }

    public void RemoveLineaReserva(LineaReservaDTO linea)
    {
        Reserva.LineasReserva.Remove(linea);
    }

    public void UpdateTiempoReserva(LineaReservaDTO linea, TiempoReserva nuevoTiempo)
    {
        linea.TiempoReserva = nuevoTiempo;
        linea.PrecioSubtotal = CalcularSubtotal(linea.PrecioReserva, nuevoTiempo);
    }

    public void ClearReservaCart()
    {
        Reserva.LineasReserva.Clear();
    }

    public void ResetReserva()
    {
        Reserva = new ReservaDTO
        {
            LineasReserva = new List<LineaReservaDTO>()
        };
    }

    private static double CalcularSubtotal(double precioReserva, TiempoReserva tiempo)
    {
        int factor = tiempo switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => 1
        };

        return precioReserva * factor;
    }
}