
using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;
using System.Collections.Generic;


namespace AppForSEII.UIT.EncargosPiezas3D
{
    public class ListPiezas3DParaEncargarPO : PageObject
    {
        private By _nombreFiltroBy = By.Id("nombreFiltro");
        private By _categoriaFiltroBy = By.Id("categoriaFiltro");
        private By _buscarPiezasBy = By.Id("SearchPiezas");
        private By _tablaPiezasBy = By.Id("TableOfPiezas");
        private By _finalizarEncargoBy = By.Id("FinalizarEncargo");
        private By _cartTotalPriceBy = By.Id("CartTotalPrice");

        public ListPiezas3DParaEncargarPO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }
        public void FilterPiezas(string nombre, string categoria)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            string categoriaMostrada = categoria switch
            {
                "Decoracion" => "Decoración",
                "MiniaturasYMaquetas" => "Miniaturas y Maquetas",
                "Repuestos" => "Repuestos",
                "HerramientasYAccesorios" => "Herramientas y Accesorios",
                _ => categoria
            };
            wait.Until(driver =>
            {
                try
                {
                    var filtroNombre = driver.FindElement(_nombreFiltroBy);

                    if (!filtroNombre.Displayed || !filtroNombre.Enabled)
                        return false;

                    filtroNombre.Clear();
                    filtroNombre.SendKeys(nombre);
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
            wait.Until(driver =>
            {
                try
                {
                    var categoriaFiltro = driver.FindElement(_categoriaFiltroBy);
                    if (!categoriaFiltro.Displayed || !categoriaFiltro.Enabled)
                        return false;
                    new SelectElement(categoriaFiltro).SelectByValue(categoria);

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

            wait.Until(driver =>
            {
                try
                {
                    var boton = driver.FindElement(_buscarPiezasBy);

                    if (!boton.Displayed || !boton.Enabled)
                        return false;

                    boton.Click();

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

            wait.Until(driver =>
            {
                try
                {
                    var mensaje = driver.FindElements(By.Id("NoPiezasEncontradas"))
                        .FirstOrDefault();

                    if (mensaje != null && mensaje.Displayed)
                        return true;

                    var tabla = driver.FindElements(_tablaPiezasBy).FirstOrDefault();

                    if (tabla == null)
                        return false;

                    var filas = tabla.FindElements(By.CssSelector("tbody tr"));

                    return filas.Count > 0 && filas.All(fila =>
                        (string.IsNullOrEmpty(nombre) ||
                        fila.Text.Contains(nombre, StringComparison.OrdinalIgnoreCase)) &&
                        (string.IsNullOrEmpty(categoria) ||
                        fila.Text.Contains(categoriaMostrada, StringComparison.OrdinalIgnoreCase)));
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public void AddPieza(int piezaId)
        {
            By botonAnadir = By.Id($"AddPieza_{piezaId}");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.Until(driver =>
            {
                try
                {
                    var boton = driver.FindElement(botonAnadir);

                    if (boton.Displayed && boton.Enabled)
                    {
                        boton.Click();
                        return true;
                    }

                    return false;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public void RemovePieza(int piezaId)
        {
            By botonEliminar = By.Id($"RemovePieza_{piezaId}");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            wait.Until(driver =>
            {
                try
                {
                    var boton = driver.FindElement(botonEliminar);

                    if (boton.Displayed && boton.Enabled)
                    {
                        boton.Click();
                        return true;
                    }

                    return false;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public void FinalizarEncargo()
        {
            WaitForBeingClickable(_finalizarEncargoBy);
            _driver.FindElement(_finalizarEncargoBy).Click();
        }

        public string GetCartTotalPrice()
        {
            WaitForBeingVisible(_cartTotalPriceBy);
            return _driver.FindElement(_cartTotalPriceBy).Text;
        }

        public bool CheckListOfPiezas(List<string[]> expectedPiezas)
        {
            return CheckBodyTable(expectedPiezas, _tablaPiezasBy);
        }

        public bool CheckPiezaEnCarrito(int piezaId)
        {
            By piezaEnCarrito = By.Id($"CartPieza_{piezaId}");

            WaitForBeingVisible(piezaEnCarrito);

            return _driver.FindElement(piezaEnCarrito).Displayed;
        }

        public bool CheckPiezaNoEnCarrito(int piezaId)
        {
            By piezaEnCarrito = By.Id($"CartPieza_{piezaId}");

            return _driver.FindElements(piezaEnCarrito).Count == 0;
        }

        public bool CheckFinalizarEncargoDisabled()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));

            return wait.Until(driver =>
            {
                try
                {
                    var boton = driver.FindElement(_finalizarEncargoBy);
                    return !boton.Enabled;
                }
                catch (NoSuchElementException)
                {
                    return false;
                }
                catch (StaleElementReferenceException)
                {
                    return false;
                }
            });
        }

        public bool CheckNoPiezasEncontradas(){
            By mensaje = By.Id("NoPiezasEncontradas");
            return _driver.FindElements(mensaje).Count > 0;
            }
        
        public bool CheckNoMaterialDisponible()
        {
            By mensaje = By.Id("NoMaterialDisponible");
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            return wait.Until(driver =>
            {
                var elemento = driver.FindElements(mensaje).FirstOrDefault();
                return elemento != null && elemento.Displayed;
            });
        }

        public int GetPiezaIdByName(string nombrePieza)
        {
            string nombreId = nombrePieza.Replace(" ", "_");

            By filaBy = By.Id($"PiezaRow_{nombreId}");

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            string? id = wait.Until(driver =>
            {
                try
                {
                    var fila = driver.FindElement(filaBy);
                    return fila.GetAttribute("data-pieza-id");
                }
                catch (NoSuchElementException)
                {
                    return null;
                }
                catch (StaleElementReferenceException)
                {
                    return null;
                }
            });

            if (!int.TryParse(id, out int piezaId))
            {
                throw new InvalidOperationException(
                    $"No se pudo obtener el ID de la pieza {nombrePieza}.");
            }

            return piezaId;
        }
    }
}
