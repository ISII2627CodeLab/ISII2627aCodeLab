using AppForSEII.UIT.Shared;
using System.Globalization;

namespace AppForSEII.UIT.CompraAccesorios {
    public class DetailCompraAccesorios_PO : PageObject {

        public DetailCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        public bool CheckDetalleCompra(string nombreApellidos, string direccion, string telefono,
                                       string metodoPago, DateTime fechaCompra, string precioTotal) {
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombreApellidos);
            result = result && _driver.FindElement(By.Id("DireccionEnvio")).Text.Contains(direccion);
            result = result && _driver.FindElement(By.Id("Telefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && Normalizar(_driver.FindElement(By.Id("PrecioTotal")).Text).Contains(precioTotal);

            //la fecha de compra tiene que ser "ahora" (menos de 1 minuto de diferencia)
            var fechaReal = DateTime.ParseExact(_driver.FindElement(By.Id("FechaCompra")).Text,
                "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            result = result && ((fechaReal - fechaCompra).Duration() < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool CheckListaAccesoriosComprados(List<string[]> accesoriosEsperados) {
            return CheckBodyTable(accesoriosEsperados, By.Id("AccesoriosComprados"));
        }

        private static string Normalizar(string texto) => texto.Replace(',', '.');
    }
}
