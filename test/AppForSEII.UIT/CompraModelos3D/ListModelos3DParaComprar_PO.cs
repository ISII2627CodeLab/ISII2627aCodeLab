using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class ListModelos3DParaComprar_PO : PageObject {

        private By _nombreModeloBy = By.Id("nombreModelo");
        private By _categoriaModeloBy = By.Id("categoriaModelo");
        private By _buscarModelosBy = By.Id("buscarModelos");
        private By _comprarModelosBy = By.Id("comprarModelos");
        private By _tablaModelosBy = By.Id("TablaModelos");

        private IWebElement _nombreModelo() => _driver.FindElement(_nombreModeloBy);
        private IWebElement _categoriaModelo() => _driver.FindElement(_categoriaModeloBy);
        private IWebElement _buscarModelosButton() => _driver.FindElement(_buscarModelosBy);
        private IWebElement _comprarModelosButton() => _driver.FindElement(_comprarModelosBy);

        public ListModelos3DParaComprar_PO(IWebDriver driver, ITestOutputHelper output): base(driver, output) {}

        public void FiltrarModelos(string filtroNombre, string filtroCategoria) {
            WaitForBeingVisible(_nombreModeloBy);
            _nombreModelo().Clear();
            _nombreModelo().SendKeys(filtroNombre);
            _categoriaModelo().Clear();
            _categoriaModelo().SendKeys(filtroCategoria);
            _buscarModelosButton().Click();
            //esperamos 2 segundos a que la tabla se recargue con la respuesta de la API
            System.Threading.Thread.Sleep(2000);
        }

        public void SeleccionarModelos(List<int> modelosId) {
            foreach (var modeloId in modelosId) {
                WaitForBeingVisible(By.Id($"modeloParaComprar_{modeloId}"));
                _driver.FindElement(By.Id($"modeloParaComprar_{modeloId}")).Click();
            }
        }

        public void QuitarModeloDelCarrito(int modeloId) {
            WaitForBeingVisible(By.Id($"modeloSeleccionado_{modeloId}"));
            _driver.FindElement(By.Id($"modeloSeleccionado_{modeloId}")).Click();
        }

        public void ComprarModelos() {
            WaitForBeingClickable(_comprarModelosBy);
            _comprarModelosButton().Click();
        }

        public bool CheckListaModelos(List<string[]> modelosEsperados) {
            return CheckBodyTable(modelosEsperados, _tablaModelosBy);
        }

        public bool CheckComprarDesactivado() {
            //devuelve true si el botón está desactivado
            return !(_comprarModelosButton().Enabled);
        }

        public bool CheckMensajeNoHayModelos(string mensajeEsperado) {
            return _driver.PageSource.Contains(mensajeEsperado);
        }
    }
}