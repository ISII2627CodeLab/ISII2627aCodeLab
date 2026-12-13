using AppForSEII.UIT.Shared;
using System.Globalization;

namespace AppForSEII.UIT.CompraModelos3D {
    public class DetailCompraModelo3D_PO : PageObject {

        public DetailCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output): base(driver, output) {}

        public bool CheckDetalleCompra(string nombreApellidos, string correo, string descripcion, DateTime fechaCompra, string precioTotal) {
            WaitForBeingVisible(By.Id("NombreApellidos"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombreApellidos);
            result = result && _driver.FindElement(By.Id("CorreoElectronico")).Text.Contains(correo);
            result = result && _driver.FindElement(By.Id("Descripcion")).Text.Contains(descripcion);
            result = result && _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotal);

            //la fecha de compra tiene que ser "ahora" (menos de 1 minuto de diferencia)
            var fechaReal = DateTime.ParseExact(_driver.FindElement(By.Id("FechaCompra")).Text,
                "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            result = result && ((fechaReal - fechaCompra).Duration() < new TimeSpan(0, 1, 0));

            return result;
        }

        public bool CheckListaModelosComprados(List<string[]> modelosEsperados) {
            return CheckBodyTable(modelosEsperados, By.Id("ModelosComprados"));
        }
    }
}