using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios {
    public class ListAccesoriosParaComprar_PO : PageObject {

        private By _nombreAccesorioBy = By.Id("nombreAccesorio");
        private By _categoriaAccesorioBy = By.Id("categoriaAccesorio");
        private By _buscarAccesoriosBy = By.Id("buscarAccesorios");
        private By _comprarAccesoriosBy = By.Id("comprarAccesorios");
        private By _tablaAccesoriosBy = By.Id("TablaAccesorios");

        private IWebElement _nombreAccesorio() => _driver.FindElement(_nombreAccesorioBy);
        private IWebElement _categoriaAccesorio() => _driver.FindElement(_categoriaAccesorioBy);
        private IWebElement _buscarAccesoriosButton() => _driver.FindElement(_buscarAccesoriosBy);
        private IWebElement _comprarAccesoriosButton() => _driver.FindElement(_comprarAccesoriosBy);

        public ListAccesoriosParaComprar_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) { }

        // categoria: texto del desplegable ("Boquillas", "Herramientas"...) o "" para "Todas las categorías"
        public void FiltrarAccesorios(string filtroNombre, string filtroCategoria) {
            WaitForBeingVisible(_nombreAccesorioBy);
            _nombreAccesorio().Clear();
            _nombreAccesorio().SendKeys(filtroNombre);
            SelectElement select = new SelectElement(_categoriaAccesorio());
            select.SelectByText(filtroCategoria == "" ? "Todas las categorías" : filtroCategoria);
            _buscarAccesoriosButton().Click();
            //esperamos a que la tabla se recargue con la respuesta de la API
            System.Threading.Thread.Sleep(2000);
        }

        public void SeleccionarAccesorios(List<int> accesoriosId) {
            foreach (var accesorioId in accesoriosId) {
                WaitForBeingVisible(By.Id($"accesorioParaComprar_{accesorioId}"));
                _driver.FindElement(By.Id($"accesorioParaComprar_{accesorioId}")).Click();
            }
        }

        public void QuitarAccesorioDelCarrito(int accesorioId) {
            WaitForBeingVisible(By.Id($"quitarAccesorio_{accesorioId}"));
            _driver.FindElement(By.Id($"quitarAccesorio_{accesorioId}")).Click();
        }

        // cambia las unidades en el carrito (FA 3.1)
        public void CambiarCantidad(int accesorioId, int cantidad) {
            By cantidadBy = By.Id($"cantidad_{accesorioId}");
            WaitForBeingVisible(cantidadBy);
            IWebElement input = _driver.FindElement(cantidadBy);
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(cantidad.ToString() + Keys.Tab);
            System.Threading.Thread.Sleep(1000);
        }

        public void FinalizarCompra() {
            WaitForBeingClickable(_comprarAccesoriosBy);
            _comprarAccesoriosButton().Click();
        }

        public bool CheckListaAccesorios(List<string[]> accesoriosEsperados) {
            return CheckBodyTable(accesoriosEsperados, _tablaAccesoriosBy);
        }

        public bool CheckFinalizarDesactivado() {
            //devuelve true si el botón está desactivado
            return !(_comprarAccesoriosButton().Enabled);
        }

        public bool CheckMensajeNoHayAccesorios(string mensajeEsperado) {
            return _driver.PageSource.Contains(mensajeEsperado);
        }

        public bool CheckMensajeStock(string mensajeEsperado) {
            WaitForBeingVisible(By.Id("mensajeStock"));
            return _driver.FindElement(By.Id("mensajeStock")).Text.Contains(mensajeEsperado);
        }
    }
}
