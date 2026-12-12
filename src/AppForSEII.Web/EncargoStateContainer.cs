using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class EncargoStateContainer
    {
        public EncargoCreateDTO Encargo { get; private set; } = new()
        {
            LineasEncargo = new List<LineaEncargoDTO>()
        };

        public MetodoPago? MetodoPagoSeleccionado { get; set; }
        public string? MensajeStockInsuficiente { get; private set; }

        private readonly Dictionary<int, Pieza3DSelectDTO> _piezasSeleccionadas = new();

        public Pieza3DSelectDTO? ObtenerPieza(int piezaId)
        {
            return _piezasSeleccionadas.TryGetValue(piezaId, out var pieza) ? pieza : null;
        }

        public bool AddPiezaToEncargo(Pieza3DSelectDTO pieza)
        {
            if (Encargo.LineasEncargo.Any(li => li.Pieza3DId == pieza.Id))
            {
                return true;
            }

            // Primero intentamos utilizar el material por defecto
            var materialSeleccionado = pieza.MaterialesCompatibles
                .FirstOrDefault(m =>
                    m.MaterialId == pieza.MaterialId &&
                    m.StockGramos >= pieza.PesoGramos);
            // Si el material por defecto no tiene stock, seleccionamos el material disponible mkas barato
            if (materialSeleccionado == null)
            {
                materialSeleccionado = pieza.MaterialesCompatibles
                    .Where(m => m.StockGramos >= pieza.PesoGramos)
                    .OrderBy(m => m.PrecioPorGramo)
                    .FirstOrDefault();
            }

            if (materialSeleccionado == null)
            {
                return false;
            }

            _piezasSeleccionadas[pieza.Id] = pieza;
            Encargo.LineasEncargo.Add(new LineaEncargoDTO()
            {
                Pieza3DId = pieza.Id,
                NombrePieza = pieza.Nombre,
                MaterialNombre = materialSeleccionado.Nombre,
                MaterialId = materialSeleccionado.MaterialId,
                PrecioUnidad = pieza.PesoGramos * materialSeleccionado.PrecioPorGramo,
                Cantidad = 1
            });
            ComputeTotals();
            return true;
        }

        public void RemovePiezaFromEncargo(LineaEncargoDTO linea)
        {
            Encargo.LineasEncargo.Remove(linea);
            _piezasSeleccionadas.Remove(linea.Pieza3DId);
            ComputeTotals();
        }

        public bool CambiarMaterial(int piezaId, int materialId)
        {
            //recuperamos la pieza seleccionada
            if (!_piezasSeleccionadas.TryGetValue(piezaId, out var pieza))
                return false;

            //recupera tambien su linea en el encargo
            var linea = Encargo.LineasEncargo
                .FirstOrDefault(li => li.Pieza3DId == piezaId);

            if (linea == null)
                return false;

            // Comprobamos que el material sea compatible y tenga stock suficiente
            var material = pieza.MaterialesCompatibles
                .FirstOrDefault(m =>
                    m.MaterialId == materialId &&
                    m.StockGramos >= pieza.PesoGramos * linea.Cantidad);

            if (material == null)
                return false;

            // Actualizamos el material seleccionado
            linea.MaterialId = material.MaterialId;
            linea.MaterialNombre = material.Nombre;

            // Recalculamos el precio por unidad
            linea.PrecioUnidad =
                pieza.PesoGramos * material.PrecioPorGramo;

            // Actualizamos los subtotales y el precio total
            ComputeTotals();

            return true;
        }

        private void ComputeTotals()
        {
            foreach (var linea in Encargo.LineasEncargo)
            {
                linea.Subtotal = linea.Cantidad * linea.PrecioUnidad;
            }
        }

        public void GuardarMensajeStockInsuficiente(string mensaje)
        {
            MensajeStockInsuficiente = mensaje;
        }

        public void LimpiarMensajeStockInsuficiente()
        {
            MensajeStockInsuficiente = null;
        }
        public void ClearEncargo()
        {
            Encargo = new EncargoCreateDTO()
            {
                LineasEncargo = new List<LineaEncargoDTO>()
            };
            MetodoPagoSeleccionado = null;
            _piezasSeleccionadas.Clear();
            MensajeStockInsuficiente = null;
        }
    }
}