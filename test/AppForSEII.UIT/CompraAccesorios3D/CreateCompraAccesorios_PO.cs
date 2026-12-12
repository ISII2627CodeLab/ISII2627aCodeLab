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
            //Blazor puede volver a pintar la fila mientras escribimos: si el elemento queda obsoleto, lo buscamos de nuevo
            for (int intento = 0; intento < 3; intento++) {
                try {
                    IWebElement input = _driver.FindElement(cantidadBy);
                    //seleccionamos el número que hay, escribimos el nuevo y pulsamos Tab para que se actualice
                    input.SendKeys(Keys.Control + "a");
                    input.SendKeys(cantidad.ToString() + Keys.Tab);
                    break;
                } catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(500);
                }
            }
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
            string real = Normalizar(LeerTexto(By.Id($"LineaCompra_{accesorioId}")));
            bool ok = real.EndsWith(subtotalEsperado);
            if (!ok) _output.WriteLine($"[Create] Subtotal: se esperaba que acabara en '{subtotalEsperado}' y la fila dice '{real}'");
            return ok;
        }

        public bool CheckPrecioTotal(string precioTotalEsperado) {
            string real = Normalizar(LeerTexto(By.Id("PrecioTotal")));
            bool ok = real.Contains(precioTotalEsperado);
            if (!ok) _output.WriteLine($"[Create] PrecioTotal: se esperaba '{precioTotalEsperado}' y se ve '{real}'");
            return ok;
        }

        public bool CheckValidationError(string errorEsperado) {
            //la validación de Blazor puede tardar un instante en pintarse: esperamos hasta 5 s
            for (int i = 0; i < 10; i++) {
                if (_driver.PageSource.Contains(errorEsperado)) return true;
                System.Threading.Thread.Sleep(500);
            }
            _output.WriteLine($"[Create] No aparece '{errorEsperado}'. Mensajes de validación en pantalla: " +
                string.Join(" | ", _driver.FindElements(By.CssSelector(".validation-message, .validation-errors li"))
                    .Select(e => e.Text)));
            return false;
        }

        // lee el texto de un elemento; si Blazor lo repinta mientras tanto, lo busca otra vez
        private string LeerTexto(By by) {
            for (int intento = 0; intento < 3; intento++) {
                try {
                    return _driver.FindElement(by).Text;
                } catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(500);
                }
            }
            return _driver.FindElement(by).Text;
        }

        // la página formatea con "F2" (15.00 o 15,00 según la cultura): comparamos siempre con punto
        private static string Normalizar(string texto) => texto.Replace(',', '.');
    }
}
