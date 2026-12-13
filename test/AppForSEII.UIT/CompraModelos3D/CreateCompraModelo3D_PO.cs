using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class CreateCompraModelo3D_PO : PageObject {

        private By _nombreClienteBy = By.Id("NombreCliente");
        private IWebElement _nombreCliente() => _driver.FindElement(_nombreClienteBy);
        private IWebElement _apellidosCliente() => _driver.FindElement(By.Id("ApellidosCliente"));
        private IWebElement _direccionFacturacion() => _driver.FindElement(By.Id("DireccionFacturacion"));
        private IWebElement _metodoPago() => _driver.FindElement(By.Id("MetodoPago"));
        private IWebElement _descripcion() => _driver.FindElement(By.Id("Descripcion"));

        public CreateCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output): base(driver, output) {}

        public void RellenarDatosCompra(string nombre, string apellidos, string direccion, string metodoPago, string descripcion) {
            WaitForBeingVisible(_nombreClienteBy);
            _nombreCliente().SendKeys(nombre);
            _apellidosCliente().SendKeys(apellidos);
            _direccionFacturacion().SendKeys(direccion);

            //elegimos el método de pago en la lista desplegable
            SelectElement selectElement = new SelectElement(_metodoPago());
            selectElement.SelectByText(metodoPago);

            _descripcion().SendKeys(descripcion);
        }

        public void CambiarLicencias(int modeloId, int cantidad) {
            By licenciasBy = By.Id($"cantidadLicencias_{modeloId}");
            WaitForBeingVisible(licenciasBy);
            IWebElement licencias = _driver.FindElement(licenciasBy);
            //seleccionamos el número que hay, escribimos el nuevo y pulsamos Tab para que se actualice
            licencias.SendKeys(Keys.Control + "a");
            licencias.SendKeys(cantidad.ToString() + Keys.Tab);
            System.Threading.Thread.Sleep(1000);
        }

        public void PulsarConfirmarYPagar() {
            WaitForBeingClickable(By.Id("ConfirmarYPagar"));
            _driver.FindElement(By.Id("ConfirmarYPagar")).Click();
        }

        public void PulsarModificarModelos() {
            _driver.FindElement(By.Id("ModificarModelos")).Click();
        }

        public bool CheckListaModelosSeleccionados(List<string[]> modelosEsperados) {
            return CheckBodyTable(modelosEsperados, By.Id("TablaModelosSeleccionados"));
        }

        public bool CheckNombreCliente(string nombreEsperado) {
            WaitForBeingVisible(_nombreClienteBy);
            return _nombreCliente().GetDomProperty("value") == nombreEsperado;
        }

        public bool CheckSubtotal(int modeloId, string subtotalEsperado) {
            //el subtotal es la última columna de la fila
            return _driver.FindElement(By.Id($"LineaCompra_{modeloId}")).Text.EndsWith(subtotalEsperado);
        }

        public bool CheckPrecioTotal(string precioTotalEsperado) {
            return _driver.FindElement(By.Id("PrecioTotal")).Text.Contains(precioTotalEsperado);
        }

        public bool CheckAvisoLicencia(int modeloId, string avisoEsperado) {
            WaitForBeingVisible(By.Id($"avisoLicencia_{modeloId}"));
            return _driver.FindElement(By.Id($"avisoLicencia_{modeloId}")).Text.Contains(avisoEsperado);
        }

        public bool CheckValidationError(string errorEsperado) {
            return _driver.PageSource.Contains(errorEsperado);
        }
    }
}