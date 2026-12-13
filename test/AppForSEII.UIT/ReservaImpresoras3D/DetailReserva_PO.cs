using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaImpresoras3D
{
    public class DetailReserva_PO : PageObject
    {
        private readonly By _nombreApellidos = By.Id("DetailCliente");
        private readonly By _direccionFacturacion = By.Id("DetailDireccionFacturacion");
        private readonly By _metodoPago = By.Id("DetailMetodoPago");
        private readonly By _precioTotal = By.Id("DetailPrecioTotal");
        private readonly By _tableReserved = By.Id("TableOfLineasReservaDetalle");

        public DetailReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckReservaDetail(string nombreCompleto, string direccion, string metodoPago, string precioTotal)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            return wait.Until(driver =>
            {
                try
                {
                    var clienteEl = driver.FindElement(_nombreApellidos);
                    var direccionEl = driver.FindElement(_direccionFacturacion);
                    var metodoEl = driver.FindElement(_metodoPago);
                    var totalEl = driver.FindElement(_precioTotal);

                    return clienteEl.Displayed
                        && totalEl.Displayed
                        && clienteEl.Text.Contains(nombreCompleto)
                        && direccionEl.Text.Contains(direccion)
                        && metodoEl.Text.Contains(metodoPago)
                        && totalEl.Text.Contains(precioTotal);
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
            });
        }

        public bool CheckListOfReservedImpresoras(List<string[]> expectedLines)
        {
            return CheckBodyTable(expectedLines, _tableReserved);
        }
    }
}