
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using Xunit.Abstractions;
using System.Collections.Generic;

namespace AppForSEII.UIT.EncargosPiezas3D
{
    public class DetailEncargoPO : PageObject
    {
        private By _nombreClienteBy = By.Id("DetailNombreCliente");
        private By _apellidosClienteBy = By.Id("DetailApellidosCliente");
        private By _direccionEnvioBy = By.Id("DetailDireccionEnvio");
        private By _numeroTelefonoBy = By.Id("DetailNumeroTelefono");
        private By _metodoPagoBy = By.Id("DetailMetodoPago");
        private By _descripcionBy = By.Id("DetailDescripcion");

        private By _tablaLineasEncargoBy = By.Id("TableOfLineasEncargo");
        private By _totalPriceBy = By.Id("TotalPrice");

        public DetailEncargoPO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
            
        }

        public string GetCustomerName()
        {
            WaitForBeingVisible(_nombreClienteBy);
            return _driver.FindElement(_nombreClienteBy).Text;
        }

        public string GetCustomerSurname()
        {
            return _driver.FindElement(_apellidosClienteBy).Text;
        }

        public string GetShippingAddress()
        {
            return _driver.FindElement(_direccionEnvioBy).Text;
        }

        public string GetPhoneNumber()
        {
            return _driver.FindElement(_numeroTelefonoBy).Text;
        }

        public string GetPaymentMethod()
        {
            return _driver.FindElement(_metodoPagoBy).Text;
        }

        public string GetDescription()
        {
            return _driver.FindElement(_descripcionBy).Text;
        }

        public string[] GetEncargoLineData(int piezaId)
        {
            By linea = By.Id($"LineaEncargo_{piezaId}");

            WaitForBeingVisible(linea);

            var columnas = _driver.FindElement(linea)
                .FindElements(By.TagName("td"));

            return new[]
            {
                columnas[0].Text, // Pieza
                columnas[1].Text, // Material
                columnas[2].Text, // Cantidad
                columnas[3].Text, // Precio unidad
                columnas[4].Text, // Subtotal
                columnas[5].Text  // Descripción
            };
        }

        public bool CheckEncargoLines(List<string[]> expectedLines)
        {
            return CheckBodyTable(expectedLines, _tablaLineasEncargoBy);
        }

        public string GetTotalPrice()
        {
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text;
        }

        public bool CheckCustomerData(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago)
        {
            var nombreReal = GetCustomerName();
            var apellidosReal = GetCustomerSurname();
            var direccionReal = GetShippingAddress();
            var telefonoReal = GetPhoneNumber();
            var metodoPagoReal = GetPaymentMethod();


            return nombreReal.Contains(nombre)
                && apellidosReal.Contains(apellidos)
                && direccionReal.Contains(direccion)
                && telefonoReal.Contains(telefono)
                && metodoPagoReal.Contains(metodoPago);
        }
    }
}
