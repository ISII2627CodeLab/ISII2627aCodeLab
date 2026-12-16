using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaImpresoras3D
{
    public class SelectImpresorasForReserva_PO : PageObject
    {
        private readonly By _inputNombre = By.Id("inputNombre");
        private readonly By _selectTipo = By.Id("selectTipo");
        private readonly By _btnBuscar = By.Id("btnBuscar");
        private readonly By _tableImpresoras = By.Id("TableOfImpresoras");
        private readonly By _btnReservarImpresoras = By.Id("btnReservarImpresoras");

        public SelectImpresorasForReserva_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void SearchImpresoras(string nombre, string tipo)
        {
            // Si la página aún no es interactiva (circuito de Blazor sin conectar) el primer intento puede
            // perderse: la tabla no se filtra. Por eso se repite la búsqueda hasta 3 veces.
            const int maxIntentos = 3;
            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                FillFiltersAndPressSearch(nombre, tipo);

                if (WaitForFilteredResults(nombre, tipo, TimeSpan.FromSeconds(6)))
                    return;

                _output.WriteLine($"Intento {intento}: la tabla no refleja el filtro (nombre='{nombre}', tipo='{tipo}').");
            }
        }

        private void FillFiltersAndPressSearch(string nombre, string tipo)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            string targetText = string.IsNullOrWhiteSpace(tipo) ? "Todos los tipos" : tipo;

            wait.Until(driver =>
            {
                try
                {
                    var input = driver.FindElement(_inputNombre);
                    if (!input.Displayed || !input.Enabled) return false;
                    input.Clear();
                    if (!string.IsNullOrEmpty(nombre))
                    {
                        input.SendKeys(nombre);
                    }
                    input.SendKeys(Keys.Tab);
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });

            wait.Until(driver =>
            {
                try
                {
                    var selectEl = driver.FindElement(_selectTipo);
                    if (!selectEl.Displayed || !selectEl.Enabled) return false;
                    var select = new SelectElement(selectEl);

                    bool isAlreadySelected =
                        string.Equals(select.SelectedOption.Text, targetText, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrWhiteSpace(tipo) &&
                         string.Equals(select.SelectedOption.GetAttribute("value"), tipo, StringComparison.OrdinalIgnoreCase));

                    if (!isAlreadySelected)
                    {
                        var option = select.Options.FirstOrDefault(o =>
                            string.Equals(o.Text, targetText, StringComparison.OrdinalIgnoreCase) ||
                            (!string.IsNullOrWhiteSpace(tipo) &&
                             string.Equals(o.GetAttribute("value"), tipo, StringComparison.OrdinalIgnoreCase)));

                        if (option != null)
                        {
                            var val = option.GetAttribute("value");
                            if (!string.IsNullOrEmpty(val))
                                select.SelectByValue(val);
                            else
                                select.SelectByText(option.Text);
                        }
                        else
                        {
                            select.SelectByText(targetText);
                        }
                    }
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });

            wait.Until(driver =>
            {
                try
                {
                    var btn = driver.FindElement(_btnBuscar);
                    if (!btn.Displayed || !btn.Enabled) return false;
                    btn.Click();
                    return true;
                }
                catch (StaleElementReferenceException) { return false; }
                catch (NoSuchElementException) { return false; }
            });
        }

        // Espera a que la tabla muestre solo impresoras que cumplen el filtro (o el aviso de "sin resultados")
        private bool WaitForFilteredResults(string nombre, string tipo, TimeSpan timeout)
        {
            var wait = new WebDriverWait(_driver, timeout);
            try
            {
                return wait.Until(driver =>
                {
                    try
                    {
                        var warning = driver.FindElements(By.CssSelector(".alert-warning")).FirstOrDefault();
                        if (warning != null && warning.Displayed)
                            return true;

                        var rows = driver.FindElements(By.CssSelector("#TableOfImpresoras tbody tr"));
                        return rows.Count > 0 && rows.All(r =>
                        {
                            var cells = r.FindElements(By.TagName("td"));
                            bool nombreOk = string.IsNullOrWhiteSpace(nombre) ||
                                            r.Text.Contains(nombre, StringComparison.OrdinalIgnoreCase);
                            bool tipoOk = string.IsNullOrWhiteSpace(tipo) ||
                                          (cells.Count > 2 &&
                                           cells[2].Text.Trim().Equals(tipo, StringComparison.OrdinalIgnoreCase));
                            return nombreOk && tipoOk;
                        });
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

       public void AddImpresoraByName(string nombreImpresora)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    var rows = driver.FindElements(
                        By.CssSelector("#TableOfImpresoras tbody tr"));

                    var row = rows.FirstOrDefault(r =>
                        r.Text.Contains(
                            nombreImpresora,
                            StringComparison.OrdinalIgnoreCase));

                    if (row == null)
                        return false;

                    var button = row.FindElements(By.TagName("button"))
                        .FirstOrDefault(b => b.Displayed && b.Enabled);

                    if (button == null)
                        return false;

                    button.Click();
                    return true;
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

        public void ClickReservarImpresoras()
        {
            WaitForBeingClickable(_btnReservarImpresoras);
            _driver.FindElement(_btnReservarImpresoras).Click();
        }
        public void QuitarImpresoraPorNombre(string nombreImpresora)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(driver =>
            {
                try
                {
                    // Primero intenta quitarla desde la lista de Selección actual
                    var items = driver.FindElements(By.CssSelector("#SelectedImpresorasList li"));
                    var item = items.FirstOrDefault(li =>
                        li.Text.Contains(nombreImpresora, StringComparison.OrdinalIgnoreCase));

                    if (item != null)
                    {
                        var btnList = item.FindElements(By.TagName("button"))
                            .FirstOrDefault(b => b.Displayed && b.Enabled);
                        if (btnList != null)
                        {
                            btnList.Click();
                            return true;
                        }
                    }

                    // si no está en la lista lateral, busca su fila en #TableOfImpresoras y pulsa su botón Quitar
                    var rows = driver.FindElements(By.CssSelector("#TableOfImpresoras tbody tr"));
                    var row = rows.FirstOrDefault(r =>
                        r.Text.Contains(nombreImpresora, StringComparison.OrdinalIgnoreCase));

                    if (row == null)
                        return false;

                    var button = row.FindElements(By.TagName("button"))
                        .FirstOrDefault(b => b.Displayed && b.Enabled);

                    if (button == null)
                        return false;

                    button.Click();
                    return true;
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

        public bool CheckListOfImpresoras(List<string[]> expectedImpresoras)
        {
            return CheckBodyTable(expectedImpresoras, _tableImpresoras);
        }

        public bool CheckAllImpresorasAreOfType(string tipoEsperado)
        {
            // Espera a que la tabla se refresque y comprueba que TODAS las filas son del tipo filtrado
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                return wait.Until(driver =>
                {
                    try
                    {
                        var rows = driver.FindElements(By.CssSelector("#TableOfImpresoras tbody tr"));
                        return rows.Count > 0 && rows.All(r =>
                        {
                            var cells = r.FindElements(By.TagName("td"));
                            return cells.Count > 2 &&
                                   cells[2].Text.Trim().Equals(tipoEsperado, StringComparison.OrdinalIgnoreCase);
                        });
                    }
                    catch (StaleElementReferenceException)
                    {
                        return false;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                _output.WriteLine("No todas las impresoras mostradas son del tipo " + tipoEsperado);
                return false;
            }
        }

        public bool CheckTableOfImpresorasIsVisible()
        {
            WaitForBeingVisible(_tableImpresoras);
            return _driver.FindElement(_tableImpresoras).Displayed;
        }

        public bool CheckReservarButtonNotAvailable()
        {
            WaitForBeingVisible(_btnReservarImpresoras);
            return !_driver.FindElement(_btnReservarImpresoras).Enabled;
        }

        public bool CheckMessageError(string expectedMessage)
    {
        var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        try
        {
         return wait.Until(driver =>
        {
            try
            {
                var elementos = driver.FindElements(By.CssSelector("#ErrorsShown, .alert-warning, .alert-danger"));
                return elementos.Any(el => el.Displayed && el.Text.Contains(expectedMessage));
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