using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios {
    public class CreateCompraAccesorios_PO : PageObject {

        private By _nombreClienteBy = By.Id("NombreCliente");
        private IWebElement _nombreCliente() => _driver.FindElement(_nombreClienteBy);
        private IWebElement _apellidosCliente() => _driver.FindElement(By.Id("ApellidosCliente"));
        private IWebElement _direccionEnvio() => _driver.FindElement(By.Id("DireccionEnvio"));
        private IWebElement _numeroTelefono() => _driver.FindElement(By.Id("NumeroTelefono"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));

        public CreateCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        public void RellenarDatosCompra(string nombre, string apellidos, string direccion, string telefono, string metodoPago) {
            WaitForBeingVisible(_nombreClienteBy);
            _nombreCliente().SendKeys(nombre);
            _apellidosCliente().SendKeys(apellidos);
            _direccionEnvio().SendKeys(direccion);
            _numeroTelefono().SendKeys(telefono);

            //elegimos el método de pago en la lista desplegable
            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByText(metodoPago);
        }

        // FA 5: cambia las unidades de un accesorio
        public void CambiarCantidad(int accesorioId, int cantidad) {
            By cantidadBy = By.Id($"cantidad_{accesorioId}");
            WaitForBeingVisible(cantidadBy);
            IWebElement input = _driver.FindElement(cantidadBy);
            //seleccionamos el número que hay, escribimos el nuevo y pulsamos Tab para que se actualice
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(cantidad.ToString() + Keys.Tab);
            System.Threading.Thread.Sleep(1000);
        }

        public void PulsarConfirmarYPagar() {
            WaitForBeingClickable(By.Id("ConfirmarYPagar"));
            _driver.FindElement(By.Id("ConfirmarYPagar")).Click();
        }

        public void PulsarModificarAccesorios() {
            _driver.FindElement(By.Id("ModificarAccesorios")).Click();
        }

        public bool CheckListaAccesoriosSeleccionados(List<string[]> accesoriosEsperados) {
            return CheckBodyTable(accesoriosEsperados, By.Id("TablaAccesoriosSeleccionados"));
        }

        public bool CheckNombreCliente(string nombreEsperado) {
            WaitForBeingVisible(_nombreClienteBy);
            return _nombreCliente().GetDomProperty("value") == nombreEsperado;
        }

        // el subtotal es la última columna de la fila
        public bool CheckSubtotal(int accesorioId, string subtotalEsperado) {
            return Normalizar(_driver.FindElement(By.Id($"LineaCompra_{accesorioId}")).Text).EndsWith(subtotalEsperado);
        }

        public bool CheckPrecioTotal(string precioTotalEsperado) {
            return Normalizar(_driver.FindElement(By.Id("PrecioTotal")).Text).Contains(precioTotalEsperado);
        }

        public bool CheckValidationError(string errorEsperado) {
            return _driver.PageSource.Contains(errorEsperado);
        }

        // la página formatea con "F2" (15.00 o 15,00 según la cultura): comparamos siempre con punto
        private static string Normalizar(string texto) => texto.Replace(',', '.');
    }
}
