using AppForSEII.UIT.Shared;
using System.Globalization;

namespace AppForSEII.UIT.CompraAccesorios {
    public class DetailCompraAccesorios_PO : PageObject {

        public DetailCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        public bool CheckDetalleCompra(string nombreApellidos, string direccion, string telefono,
                                       string metodoPago, DateTime fechaCompra, string precioTotal) {
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;
            result &= Comprobar("NombreApellidos", nombreApellidos, t => t.Contains(nombreApellidos));
            result &= Comprobar("DireccionEnvio", direccion, t => t.Contains(direccion));
            result &= Comprobar("Telefono", telefono, t => t.Contains(telefono));
            result &= Comprobar("MetodoPago", metodoPago, t => t.Contains(metodoPago));
            result &= Comprobar("PrecioTotal", precioTotal, t => t.Contains(precioTotal));

            //la fecha de compra tiene que ser "ahora" (menos de 1 minuto de diferencia)
            string textoFecha = _driver.FindElement(By.Id("FechaCompra")).Text;
            bool fechaOk = DateTime.TryParseExact(textoFecha, "dd/MM/yyyy HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaReal)
                && (fechaReal - fechaCompra).Duration() < new TimeSpan(0, 1, 0);
            if (!fechaOk) _output.WriteLine($"[Detalle] FechaCompra: se ve '{textoFecha}', ahora es {fechaCompra:dd/MM/yyyy HH:mm:ss}");
            result &= fechaOk;

            return result;
        }

        // escribe en la salida del test lo que se ve realmente cuando un campo no coincide
        private bool Comprobar(string id, string esperado, Func<string, bool> condicion) {
            string real = _driver.FindElement(By.Id(id)).Text;
            bool ok = condicion(real);
            if (!ok) _output.WriteLine($"[Detalle] {id}: se esperaba '{esperado}' y se ve '{real}'");
            return ok;
        }

        public bool CheckListaAccesoriosComprados(List<string[]> accesoriosEsperados) {
            return CheckBodyTable(accesoriosEsperados, By.Id("AccesoriosComprados"));
        }

    }
}
