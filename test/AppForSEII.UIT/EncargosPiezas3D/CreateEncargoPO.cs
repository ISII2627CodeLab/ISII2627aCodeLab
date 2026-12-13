using System;
using System.Text.RegularExpressions;
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using System.Collections.Generic;

namespace AppForSEII.UIT.EncargosPiezas3D
{
    public class CreateEncargoPO : PageObject
    {
        private By _nombreClienteBy = By.Id("NombreCliente");
        private By _apellidosClienteBy = By.Id("ApellidosCliente");
        private By _direccionEnvioBy = By.Id("DireccionEnvio");
        private By _numeroTelefonoBy = By.Id("NumeroTelefono");
        private By _metodoPagoBy = By.Id("PaymentMethod");
        private By _descripcionBy = By.Id("Descripcion");
        private By _tablaLineasEncargoBy = By.Id("TableOfLineasEncargo");
        private By _totalPriceBy = By.Id("TotalPrice");

        private By _modifyPiezasBy = By.Id("ModifyPiezas");
        private By _submitBy = By.Id("Submit");

        private By _validationErrorBy = By.Id("ValidationError");
        private By _messageErrorBy = By.Id("MessageError");
        private By _paymentMethodValidationBy = By.Id("PaymentMethodValidation");

        public CreateEncargoPO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillCustomerName(string nombre)
        {
            WaitForBeingVisible(_nombreClienteBy);
            _driver.FindElement(_nombreClienteBy).Clear();
            _driver.FindElement(_nombreClienteBy).SendKeys(nombre);
        }

        public void FillCustomerSurname(string apellidos)
        {
            WaitForBeingVisible(_apellidosClienteBy);
            _driver.FindElement(_apellidosClienteBy).Clear();
            _driver.FindElement(_apellidosClienteBy).SendKeys(apellidos);
        }
        public void FillShippingAddress(string direccion)
        {
             WaitForBeingVisible(_direccionEnvioBy);
            _driver.FindElement(_direccionEnvioBy).Clear();
            _driver.FindElement(_direccionEnvioBy).SendKeys(direccion);
        }

        public void FillPhoneNumber(string telefono)
        {
            WaitForBeingVisible(_numeroTelefonoBy);
            _driver.FindElement(_numeroTelefonoBy).Clear();
            _driver.FindElement(_numeroTelefonoBy).SendKeys(telefono);
        }

        public void SelectPaymentMethod(string metodoPago)
        {
            WaitForBeingVisible(_metodoPagoBy);

            SelectElement selectMetodoPago = new SelectElement(_driver.FindElement(_metodoPagoBy));

            selectMetodoPago.SelectByText(metodoPago);
        }

        public void FillDescription(string descripcion)
        {
            WaitForBeingVisible(_descripcionBy);
            _driver.FindElement(_descripcionBy).Clear();
            _driver.FindElement(_descripcionBy).SendKeys(descripcion);
        }

        public void FillCustomerData(
            string nombre,
            string apellidos,
            string direccion,
            string telefono)
        {
            FillCustomerName(nombre);
            FillCustomerSurname(apellidos);
            FillShippingAddress(direccion);
            FillPhoneNumber(telefono);
        }

        public void FillEncargo(
            string nombre,
            string apellidos,
            string direccion,
            string telefono,
            string metodoPago,
            string descripcion)
        {
            FillCustomerData(nombre, apellidos, direccion, telefono);
            SelectPaymentMethod(metodoPago);
            FillDescription(descripcion);
        }

        public string GetCustomerNameValue()
        {
            return _driver.FindElement(_nombreClienteBy).GetAttribute("value") ?? string.Empty;
        }

        public string GetCustomerSurnameValue()
        {
            return _driver.FindElement(_apellidosClienteBy).GetAttribute("value") ?? string.Empty;
        }

        public string GetShippingAddressValue()
        {
            return _driver.FindElement(_direccionEnvioBy).GetAttribute("value") ?? string.Empty;
        }

        public string GetPhoneNumberValue()
        {
            return _driver.FindElement(_numeroTelefonoBy).GetAttribute("value") ?? string.Empty;
        }

        public string GetPaymentMethodValue()
        {
            SelectElement selectMetodoPago = new SelectElement(_driver.FindElement(_metodoPagoBy));
            return selectMetodoPago.SelectedOption.Text;
        }

        public string GetDescriptionValue()
        {
            return _driver.FindElement(_descripcionBy).GetAttribute("value") ?? string.Empty;
        }


        public void ModifyPiezas()
        {
            WaitForBeingClickable(_modifyPiezasBy);
            _driver.FindElement(_modifyPiezasBy).Click();
        }

        public void SubmitEncargo()
        {
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
        }

        public void ConfirmDialog()
        {
            PressOkModalDialog();
        }

        public bool CheckSubmitDisabled()
        {
            return !_driver.FindElement(_submitBy).Enabled;
        }

        public bool CheckValidationErrorDisplayed()
        {
            var errors = _driver.FindElements(_validationErrorBy);
            return errors.Count > 0 && !string.IsNullOrWhiteSpace(errors[0].Text);
        }

        public string GetValidationError()
        {
            return _driver.FindElement(_validationErrorBy).Text;
        }

        public bool CheckMessageErrorDisplayed()
        {
            return _driver.FindElements(_messageErrorBy).Count > 0;
        }

        public string GetMessageError()
        {
            return _driver.FindElement(_messageErrorBy).Text;
        }

        public bool CheckPaymentMethodErrorDisplayed(){
            var errors = _driver.FindElements(_paymentMethodValidationBy);
            return errors.Count > 0
                && errors[0].Displayed
                && !string.IsNullOrWhiteSpace(errors[0].Text);
        }

        public string GetPaymentMethodError()
        {
            return _driver.FindElement(_paymentMethodValidationBy).Text;
        }

        public bool CheckEncargoLines(List<string[]> expectedLines)
        {
            WaitForBeingVisible(_tablaLineasEncargoBy);
            var actualRows = _driver.FindElement(_tablaLineasEncargoBy)
                .FindElement(By.TagName("tbody"))
                .FindElements(By.TagName("tr"));

            if (actualRows.Count != expectedLines.Count)
            {
                _output.WriteLine($"Error: Expected number of rows: {expectedLines.Count}. Actual number of rows: {actualRows.Count}");
                return false;
            }

            bool result = true;

            for (int i = 0; i < expectedLines.Count; i++) //para que no haya errores en saltos de linea
            {
                string expectedRow = string.Join(" ", expectedLines[i]);

                string actualRow = Regex.Replace(
                    actualRows[i].Text,
                    @"\s+",
                    " "
                ).Trim();
                if (!actualRow.StartsWith(expectedRow, StringComparison.Ordinal))
                {
                    _output.WriteLine($"Error: expected row: {expectedRow}");
                    _output.WriteLine($"Actual row: {actualRow}");
                    result = false;
                }
            }

            return result;
        }

        public string GetTotalPrice()
        {
            WaitForBeingVisible(_totalPriceBy);
            return _driver.FindElement(_totalPriceBy).Text;
        }
        
        public string GetEncargoLineText(int piezaId) //para el test 4
        {
            By linea = By.Id($"LineaData_{piezaId}");

            WaitForBeingVisible(linea);

            return _driver.FindElement(linea).Text;
        }

        public string[] GetEncargoLineData(int piezaId)
        {
            By linea = By.Id($"LineaData_{piezaId}");

            WaitForBeingVisible(linea);

            var columnas = _driver.FindElement(linea)
                .FindElements(By.TagName("td"));

            var material = new SelectElement(
                columnas[2].FindElement(By.TagName("select")))
                .SelectedOption.Text.Trim();

            return new[]
            {
                columnas[0].Text.Trim(),
                columnas[1].Text.Trim(),
                material,
                columnas[3].Text.Trim(),
                columnas[4].Text.Trim(),
                columnas[5].Text.Trim(),
                columnas[6].Text.Trim()
            };
        }

        public void SelectMaterial(int piezaId, string materialNombre)
        {
            By selector = By.Id($"Material_{piezaId}");

            WaitForBeingVisible(selector);

            SelectElement select = new SelectElement(
                _driver.FindElement(selector));

            select.SelectByText(materialNombre);

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                var fila = driver.FindElement(By.Id($"LineaData_{piezaId}"));

                return fila.Text.Contains(materialNombre);
            });
        }

    }
}
