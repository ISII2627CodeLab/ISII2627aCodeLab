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

        private readonly Dictionary<int, Pieza3DSelectDTO> _piezasSeleccionadas = new();

        public Pieza3DSelectDTO? ObtenerPieza(int piezaId)
        {
            return _piezasSeleccionadas.TryGetValue(piezaId, out var pieza) ? pieza : null;
        }

        public void AddPiezaToEncargo(Pieza3DSelectDTO pieza)
        {
            if (!Encargo.LineasEncargo.Any(li => li.Pieza3DId == pieza.Id))
            {
                _piezasSeleccionadas[pieza.Id] = pieza;

                Encargo.LineasEncargo.Add(new LineaEncargoDTO()
                {
                    Pieza3DId = pieza.Id,
                    NombrePieza = pieza.Nombre,
                    MaterialNombre = pieza.MaterialNombre,
                    MaterialId = pieza.MaterialId,
                    Cantidad = 1
                });
                ComputeTotals();
            }
        }

        public void RemovePiezaFromEncargo(LineaEncargoDTO linea)
        {
            Encargo.LineasEncargo.Remove(linea);
            _piezasSeleccionadas.Remove(linea.Pieza3DId);
            ComputeTotals();
        }

        private void ComputeTotals()
        {
            foreach (var linea in Encargo.LineasEncargo)
            {
                linea.Subtotal = linea.Cantidad * linea.PrecioUnidad;
            }
        }

        public void ClearEncargo()
        {
            Encargo = new EncargoCreateDTO()
            {
                LineasEncargo = new List<LineaEncargoDTO>()
            };
            MetodoPagoSeleccionado = null;
            _piezasSeleccionadas.Clear();
        }
    }
}