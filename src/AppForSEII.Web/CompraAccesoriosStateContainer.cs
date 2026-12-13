using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class CompraAccesoriosStateContainer
    {
        public CompraAccesorioCreateDTO Compra { get; private set; }

        public double PrecioTotal => Compra.LineasCompra.Sum(l => l.PrecioUnidad * l.Cantidad);

        private readonly Dictionary<int, AccesorioDTO> _accesoriosSeleccionados = new();

        public CompraAccesoriosStateContainer()
        {
            Compra = new CompraAccesorioCreateDTO
            {
                MetodoPago = MetodoPago.TarjetaCredito,
                LineasCompra = new List<LineaCompraAccesorioDTO>()
            };
        }

        public AccesorioDTO? ObtenerAccesorio(int accesorioId)
        {
            return _accesoriosSeleccionados.TryGetValue(accesorioId, out var accesorio) ? accesorio : null;
        }

        public string? AddAccesorioToCompra(AccesorioDTO accesorio)
        {
            if (accesorio.CantidadDisponible <= 0)
            {
                return $"No hay stock disponible para '{accesorio.Nombre}'.";
            }

            _accesoriosSeleccionados[accesorio.Id] = accesorio;

            var lineaExistente = Compra.LineasCompra.FirstOrDefault(l => l.AccesorioId == accesorio.Id);
            if (lineaExistente == null)
            {
                Compra.LineasCompra.Add(new LineaCompraAccesorioDTO
                {
                    AccesorioId = accesorio.Id,
                    AccesorioNombre = accesorio.Nombre,
                    Cantidad = 1,
                    PrecioUnidad = accesorio.Precio,
                    Subtotal = accesorio.Precio
                });
                return null;
            }

            if (lineaExistente.Cantidad + 1 > accesorio.CantidadDisponible)
            {
                return $"Stock insuficiente para '{accesorio.Nombre}'. Cantidad máxima disponible: {accesorio.CantidadDisponible}.";
            }

            lineaExistente.Cantidad++;
            lineaExistente.Subtotal = lineaExistente.PrecioUnidad * lineaExistente.Cantidad;
            return null;
        }

        public string? UpdateCantidad(LineaCompraAccesorioDTO linea, int nuevaCantidad)
        {
            if (nuevaCantidad < 1)
            {
                linea.Cantidad = 1;
                linea.Subtotal = linea.PrecioUnidad * linea.Cantidad;
                return "La cantidad mínima es 1 unidad.";
            }

            var accesorio = ObtenerAccesorio(linea.AccesorioId);
            if (accesorio != null && nuevaCantidad > accesorio.CantidadDisponible)
            {
                linea.Cantidad = accesorio.CantidadDisponible;
                linea.Subtotal = linea.PrecioUnidad * linea.Cantidad;
                return $"Stock insuficiente para '{linea.AccesorioNombre}'. Cantidad máxima disponible: {accesorio.CantidadDisponible}.";
            }

            linea.Cantidad = nuevaCantidad;
            linea.Subtotal = linea.PrecioUnidad * linea.Cantidad;
            return null;
        }

        public void RemoveLineaCompra(LineaCompraAccesorioDTO linea)
        {
            Compra.LineasCompra.Remove(linea);
            _accesoriosSeleccionados.Remove(linea.AccesorioId);
        }

        public void ClearCarrito()
        {
            Compra.LineasCompra.Clear();
            _accesoriosSeleccionados.Clear();
        }

        public void CompraProcessed()
        {
            Compra = new CompraAccesorioCreateDTO
            {
                MetodoPago = MetodoPago.TarjetaCredito,
                LineasCompra = new List<LineaCompraAccesorioDTO>()
            };
            _accesoriosSeleccionados.Clear();
        }
    }
}
