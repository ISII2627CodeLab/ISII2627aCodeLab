using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaImpresoras3D
{
    public class CreateReservas_PO : PageObject
    {
        private readonly By _nombreCliente = By.Id("inputNombreCliente");
        private readonly By _apellidosCliente = By.Id("inputApellidosCliente");
        private readonly By _direccionFacturacion = By.Id("inputDireccionFacturacion");
        private readonly By _metodoPago = By.Id("selectMetodoPago");
        private readonly By _submitButton = By.Id("btnConfirmarReserva");
        private readonly By _modifyButton = By.Id("btnSeguirAnadiendo");
        private readonly By _tableSelected = By.Id("TableOfLineasReserva");
        private readonly By _errorShown = By.Id("ErrorsShown");

        public CreateReservas_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillInReservaInfo(string nombre, string apellidos, string direccion, string metodoPago)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    var el = driver.FindElement(_nombreCliente);
                    if (!el.Displayed || !el.Enabled) return false;
                    el.Clear();
                    el.SendKeys(nombre);
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });

            wait.Until(driver =>
            {
                try
                {
                    var el = driver.FindElement(_apellidosCliente);
                    if (!el.Displayed || !el.Enabled) return false;
                    el.Clear();
                    el.SendKeys(apellidos);
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });

            wait.Until(driver =>
            {
                try
                {
                    var el = driver.FindElement(_direccionFacturacion);
                    if (!el.Displayed || !el.Enabled) return false;
                    el.Clear();
                    el.SendKeys(direccion);
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });

            if (!string.IsNullOrWhiteSpace(metodoPago))
            {
                wait.Until(driver =>
                {
                    try
                    {
                        var selectEl = driver.FindElement(_metodoPago);
                        if (!selectEl.Displayed || !selectEl.Enabled) return false;
                        new SelectElement(selectEl).SelectByText(metodoPago);
                        return true;
                    }
                    catch (StaleElementReferenceException) { return false; }
                    catch (NoSuchElementException) { return false; }
                });
            }
        }

        public void ChangeTiempoReserva(string nombreImpresora, string tiempo)
        {
            By selectTiempoBy = By.Id($"tiempo_{nombreImpresora}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    IWebElement? selectEl = driver.FindElements(selectTiempoBy)
                        .FirstOrDefault(s => s.Displayed && s.Enabled);

                    if (selectEl == null)
                    {
                        var row = driver.FindElements(By.CssSelector("#TableOfLineasReserva tbody tr"))
                            .FirstOrDefault(r => r.Text.Contains(nombreImpresora, StringComparison.OrdinalIgnoreCase));
                        if (row == null) return false;

                        selectEl = row.FindElements(By.TagName("select"))
                            .FirstOrDefault(s => s.Displayed && s.Enabled);
                    }

                    if (selectEl == null) return false;

                    new SelectElement(selectEl).SelectByText(tiempo);
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });
        }

        public void RemoveImpresora(string nombreImpresora)
        {
            By btnRemove = By.Id($"remove_{nombreImpresora}");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    var btnById = driver.FindElements(btnRemove).FirstOrDefault(b => b.Displayed && b.Enabled);
                    if (btnById != null)
                    {
                        btnById.Click();
                        return true;
                    }

                    var row = driver.FindElements(By.CssSelector("#TableOfLineasReserva tbody tr"))
                        .FirstOrDefault(r => r.Text.Contains(nombreImpresora, StringComparison.OrdinalIgnoreCase));
                    if (row == null) return false;

                    var btn = row.FindElements(By.TagName("button"))
                        .FirstOrDefault(b => b.Displayed && b.Enabled);
                    if (btn == null) return false;

                    btn.Click();
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });
        }

        public void PressConfirmarReserva()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    var btn = driver.FindElement(_submitButton);
                    if (!btn.Displayed || !btn.Enabled) return false;
                    btn.Click();
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });
        }

        public void PressModifyImpresoras()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    var btn = driver.FindElement(_modifyButton);
                    if (!btn.Displayed || !btn.Enabled) return false;
                    btn.Click();
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });
        }

        public bool CheckListOfSelectedImpresoras(List<string[]> expectedItems)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                return wait.Until(driver =>
                {
                    var rows = driver.FindElements(By.CssSelector("#TableOfLineasReserva tbody tr"));
                    if (rows.Count != expectedItems.Count) return false;

                    for (int i = 0; i < expectedItems.Count; i++)
                    {
                        var cells = rows[i].FindElements(By.TagName("td"));
                        var actualValues = cells.Select(cell =>
                        {
                            var select = cell.FindElements(By.TagName("select")).FirstOrDefault();
                            if (select != null)
                            {
                                return new SelectElement(select).SelectedOption.Text.Trim();
                            }
                            return cell.Text.Trim();
                        }).ToList();

                        foreach (var expectedVal in expectedItems[i])
                        {
                            if (!actualValues.Any(v => v.Contains(expectedVal, StringComparison.OrdinalIgnoreCase)))
                            {
                                return false;
                            }
                        }
                    }

                    return true;
                });
            }
            catch (WebDriverTimeoutException)
            {
                return CheckBodyTable(expectedItems, _tableSelected);
            }
        }

        public bool CheckValidationError(string expectedError)
        {
            // Solo se buscan los mensajes de validación de Blazor (ValidationMessage / ValidationSummary).
            // Buscar en PageSource daba siempre true, porque el nombre del campo aparece en los id de los inputs.
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                return wait.Until(driver =>
                {
                    try
                    {
                        return driver
                            .FindElements(By.CssSelector(".validation-message, .validation-errors li"))
                            .Any(e => e.Displayed && e.Text.Contains(expectedError, StringComparison.OrdinalIgnoreCase));
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine("URL actual: " + _driver.Url);
                _output.WriteLine("Texto de la pagina: " + _driver.FindElement(By.TagName("body")).Text);
                return false;
            }
        }

        public bool CheckApiError(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                return wait.Until(driver =>
                {
                    try
                    {
                        var el = driver.FindElements(_errorShown).FirstOrDefault();
                        return el != null && el.Displayed && el.Text.Contains(expectedError);
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine("URL actual: " + _driver.Url);
                _output.WriteLine("Texto de la pagina: " + _driver.FindElement(By.TagName("body")).Text);
                return false;
            }
        }
    }
}