using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class CompraModelo3DStateContainer {
        public CompraModelo3DCreateDTO Compra { get; set; }

        public double PrecioTotal => Compra.LineasCompra.Sum(l => l.PrecioUnidad * l.CantidadLicencias);
        public CompraModelo3DStateContainer() {
            Compra = new CompraModelo3DCreateDTO();
            Compra.MetodoPago = MetodoPago.TarjetaCredito;
        }
        public void AddModelo3DToCompra(Modelo3DParaCompraDTO modelo) {
            if (!Compra.LineasCompra.Any(l => l.Modelo3DId == modelo.Id)) {
                LineaCompraModelo3DDetailDTO linea = new LineaCompraModelo3DDetailDTO();
                linea.Modelo3DId = modelo.Id;
                linea.NombreModelo = modelo.Nombre;
                linea.Categoria = modelo.Categoria;
                linea.Formato = modelo.Formato;
                linea.PrecioUnidad = modelo.Precio;
                linea.CantidadLicencias = 1;
                linea.FechaExpiracionLicencia = modelo.FechaExpiracionLicencia;
                Compra.LineasCompra.Add(linea);
            }
        }

        public void RemoveLineaCompra(LineaCompraModelo3DDetailDTO linea) {
            Compra.LineasCompra.Remove(linea);
        }

        public void ClearCarrito() {
            Compra.LineasCompra.Clear();
        }

        public void CompraProcessed() {
            Compra = new CompraModelo3DCreateDTO();
            Compra.MetodoPago = MetodoPago.TarjetaCredito;
        }
    }
}