
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;
using System.Collections.Generic;
using OpenQA.Selenium;

namespace AppForSEII.UIT.EncargosPiezas3D
{
    public class UCEncargos_UIT : UC_UIT
    {
        private ListPiezas3DParaEncargarPO _listPiezasPO;
        private CreateEncargoPO _createEncargoPO;
        private DetailEncargoPO _detailEncargoPO;

        private const string TestEmail = "peter@uclm.es";
        private const string TestPassword = "OtherPass12$";
        private const string TestUri = "http://localhost:5174/";

        public UCEncargos_UIT(ITestOutputHelper output) : base(output)
        {
            _driver.Navigate().GoToUrl(TestUri + "Account/Login");

            _driver.FindElement(By.Name("Input.Email")).SendKeys(TestEmail);
            _driver.FindElement(By.Name("Input.Password")).SendKeys(TestPassword);

            _driver.FindElement(By.XPath("/html/body/div[1]/main/article/div/div[1]/section/form/div[4]/button")).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.Until(driver => !driver.Url.Contains("Account/Login"));

            _driver.Navigate().GoToUrl(
                TestUri + "encargos/listpiezas3dparaencargar");

            _listPiezasPO = new ListPiezas3DParaEncargarPO(_driver, output);
            _createEncargoPO = new CreateEncargoPO(_driver, output);
            _detailEncargoPO = new DetailEncargoPO(_driver, output);
        }
        private void CompleteBasicFlow(string metodoPago)
        {
            int piezaId = _listPiezasPO.GetPiezaIdByName("Soporte Auriculares");
            _listPiezasPO.AddPieza(piezaId);

            // Comprobar el precio total del carrito
            Assert.Equal(
                "7.50 €",
                _listPiezasPO.GetCartTotalPrice().Replace(',', '.')); 
                
            _listPiezasPO.FinalizarEncargo();

            _createEncargoPO.FillEncargo(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                metodoPago,
                "Encargo de prueba UIT");

            _createEncargoPO.SubmitEncargo();
            _createEncargoPO.ConfirmDialog();

            Assert.True(_detailEncargoPO.CheckCustomerData(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                metodoPago));

            Assert.Equal(
                "Encargo de prueba UIT",
                _detailEncargoPO.GetDescription());
            
            //comprueba los datos de la pieza en el detalle del encargo
            Assert.True(_detailEncargoPO.CheckEncargoLines(
                new List<string[]>
                {
                    new[]
                    {
                        "Soporte Auriculares",
                        "PLA Premium",
                        "1",
                        "7,5 €", //7,5 en vez de 7,50 porque sino no lo reconoce
                        "7,5 €"
                    }
                }));

            //tambien el precio total del encargo sea el correcto
            Assert.Equal(
                "7,5 €",
                _detailEncargoPO.GetTotalPrice());
        }

        private void OpenEncargoWithOnePiece()
        {
            int piezaId = _listPiezasPO.GetPiezaIdByName("Soporte Auriculares");

        _listPiezasPO.AddPieza(piezaId);
            _listPiezasPO.FinalizarEncargo();
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_01_BasicFlow_CreditCard()
        {
            CompleteBasicFlow("Tarjeta de crédito");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_02_BasicFlow_PayPal()
        {
            CompleteBasicFlow("PayPal");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_03_BasicFlow_Bizum()
        {
            CompleteBasicFlow("Bizum");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_04_DefaultMaterialUnavailable()
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            
            // Buscamos la pieza cuyo material por defecto no tiene stock
            _listPiezasPO.FilterPiezas("Soporte para móvil", "");
            int piezaId = _listPiezasPO.GetPiezaIdByName("Soporte para móvil");

            Assert.True(_listPiezasPO.CheckListOfPiezas(
                new List<string[]>
                {
                    new[] { "Soporte para móvil", "Herramientas y Accesorios", "10", "PETG Negro", "80" }
                }));

            // Añadimos la pieza al carrito
            _listPiezasPO.AddPieza(piezaId);

            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(piezaId));

            // Accedemos al formulario del encargo
            _listPiezasPO.FinalizarEncargo();

            // Comprobamos que se ha seleccionado el material alternativo
            Assert.True(_createEncargoPO.CheckEncargoLines(
                new List<string[]>
                {
                    new[] { "Soporte para móvil", "Herramientas y Accesorios", "PLA Blanco", "80", "1" }
                }));

            Assert.Equal(new[]
            {
                "Soporte para móvil",
                "Herramientas y Accesorios",
                "PLA Blanco",
                "80",
                "1",
                "4,00 €",
                "4,00 €"
            },
            _createEncargoPO.GetEncargoLineData(piezaId));

            // Comprobamos el precio total
            string precioTotal = _createEncargoPO.GetTotalPrice().Replace(',', '.');

            Assert.Equal("4.00 €", precioTotal);
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_05_NoMaterialAvailable()
        {
            // Buscamos la pieza sin materiales disponibles
            _listPiezasPO.FilterPiezas("Organizador de cables", "");
            int piezaId = _listPiezasPO.GetPiezaIdByName("Organizador de cables");

            Assert.True(_listPiezasPO.CheckListOfPiezas(
                new List<string[]>
                {
                    new[] { "Organizador de cables", "Herramientas y Accesorios", "10", "PLA Gris", "80" }
                }));

            //intentamos añadir la pieza al carrito
            _listPiezasPO.AddPieza(piezaId);

            //comprobar que aparece el mensaje de falta de material
            Assert.True(_listPiezasPO.CheckNoMaterialDisponible());

            //comprobar que la pieza no se ha añadido
            Assert.True(_listPiezasPO.CheckPiezaNoEnCarrito(piezaId));

            //el boton de finalizar encargo debe seguir deshabilitado
            Assert.True(_listPiezasPO.CheckFinalizarEncargoDisabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_06_FilterByName()
        {
            _listPiezasPO.FilterPiezas("Soporte Auriculares", "");

            Assert.True(_listPiezasPO.CheckListOfPiezas(
                new List<string[]>
                {
                    new[] { "Soporte Auriculares", "Herramientas y Accesorios", "15", "PLA Premium", "150" }
                }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_07_FilterByDecoration()
        {
            _listPiezasPO.FilterPiezas("", "Decoracion");

            Assert.True(_listPiezasPO.CheckListOfPiezas(
                new List<string[]>
                {
                    new[] { "Figura Dragon", "Decoración", "10", "PETG Resistente", "80" }
                }));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_08_FilterByToolsAndAccessories()
        {
            _listPiezasPO.FilterPiezas("", "HerramientasYAccesorios");

            Assert.True(_listPiezasPO.CheckListOfPiezas(
            new List<string[]>
            {
                new[] { "Organizador de cables", "Herramientas y Accesorios", "10", "PLA Gris", "80" },
                new[] { "Portalápices", "Herramientas y Accesorios", "10", "PETG Azul", "80" },
                new[] { "Soporte Auriculares", "Herramientas y Accesorios", "15", "PLA Premium", "150" },
                new[] { "Soporte para móvil", "Herramientas y Accesorios", "10", "PETG Negro", "80" }
            })); //lista esperadaa
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_09_FilterByMiniaturesAndModels()
        {
            _listPiezasPO.FilterPiezas("", "MiniaturasYMaquetas");

            Assert.True(_listPiezasPO.CheckNoPiezasEncontradas());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_10_FilterBySpareParts()
        {
            _listPiezasPO.FilterPiezas("", "Repuestos");

            Assert.True(_listPiezasPO.CheckNoPiezasEncontradas());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_11_FilterNoResults()
        {
            _listPiezasPO.FilterPiezas("Pieza inexistente", "");
            Assert.True(_listPiezasPO.CheckNoPiezasEncontradas());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_12_EmptyCart()
        {
            Assert.True(_listPiezasPO.CheckFinalizarEncargoDisabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_13_RequiredCustomerName()
        {
            OpenEncargoWithOnePiece();

            _createEncargoPO.FillCustomerSurname("Jackson");
            _createEncargoPO.FillShippingAddress("Calle Dulcinea 2");
            _createEncargoPO.FillPhoneNumber("600123456");
            _createEncargoPO.SelectPaymentMethod("Bizum");

            _createEncargoPO.SubmitEncargo();

            Assert.True(_createEncargoPO.CheckValidationErrorDisplayed());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_14_RequiredCustomerSurname()
        {
            OpenEncargoWithOnePiece();

            _createEncargoPO.FillCustomerName("Peter");
            _createEncargoPO.FillShippingAddress("Calle Dulcinea 2");
            _createEncargoPO.FillPhoneNumber("600123456");
            _createEncargoPO.SelectPaymentMethod("Bizum");

            _createEncargoPO.SubmitEncargo();

            Assert.True(_createEncargoPO.CheckValidationErrorDisplayed());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_15_RequiredShippingAddress()
        {
            OpenEncargoWithOnePiece();

            _createEncargoPO.FillCustomerName("Peter");
            _createEncargoPO.FillCustomerSurname("Jackson");
            _createEncargoPO.FillPhoneNumber("600123456");
            _createEncargoPO.SelectPaymentMethod("Bizum");

            _createEncargoPO.SubmitEncargo();

            Assert.True(_createEncargoPO.CheckValidationErrorDisplayed());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_16_RequiredPhoneNumber()
        {
            OpenEncargoWithOnePiece();

            _createEncargoPO.FillCustomerName("Peter");
            _createEncargoPO.FillCustomerSurname("Jackson");
            _createEncargoPO.FillShippingAddress("Calle Dulcinea 2");
            _createEncargoPO.SelectPaymentMethod("Bizum");

            _createEncargoPO.SubmitEncargo();

            Assert.True(_createEncargoPO.CheckValidationErrorDisplayed());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_17_RequiredPaymentMethod()
        {
            OpenEncargoWithOnePiece();

            _createEncargoPO.FillCustomerData(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456");

            _createEncargoPO.SubmitEncargo();

            Assert.True(_createEncargoPO.CheckPaymentMethodErrorDisplayed());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_18_ModifySelectedPieces()
        {
            int idSoporte = _listPiezasPO.GetPiezaIdByName("Soporte Auriculares");
            int idFigura = _listPiezasPO.GetPiezaIdByName("Figura Dragon");
            _listPiezasPO.AddPieza(idSoporte);
            _listPiezasPO.AddPieza(idFigura);
            _listPiezasPO.FinalizarEncargo();

            _createEncargoPO.FillEncargo(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                "Bizum",
                "Descripción que debe conservarse");

            _createEncargoPO.ModifyPiezas();

            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(idSoporte));
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(idFigura));

            _listPiezasPO.RemovePieza(idFigura);

            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(idSoporte));
            Assert.True(_listPiezasPO.CheckPiezaNoEnCarrito(idFigura));

            _listPiezasPO.FinalizarEncargo();

            Assert.Equal("Peter", _createEncargoPO.GetCustomerNameValue());
            Assert.Equal("Jackson", _createEncargoPO.GetCustomerSurnameValue());
            Assert.Equal("Calle Dulcinea 2", _createEncargoPO.GetShippingAddressValue());
            Assert.Equal("600123456", _createEncargoPO.GetPhoneNumberValue());
            Assert.Equal("Bizum", _createEncargoPO.GetPaymentMethodValue());
            Assert.Equal(
                "Descripción que debe conservarse",
                _createEncargoPO.GetDescriptionValue());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_19_ChangeToValidMaterial()
        {
            // Buscamos Portalápices
            _listPiezasPO.FilterPiezas("Portalápices", "");

            int piezaId = _listPiezasPO.GetPiezaIdByName("Portalápices");

            // Añadimos la pieza al encargo
            _listPiezasPO.AddPieza(piezaId);

            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(piezaId));

            //accede al formulario
            _listPiezasPO.FinalizarEncargo();

            //comprobamos el material y precio iniciales
            Assert.Equal(new[]
            {
                "Portalápices",
                "Herramientas y Accesorios",
                "PETG Azul",
                "80",
                "1",
                "6,40 €",
                "6,40 €"
            },
            _createEncargoPO.GetEncargoLineData(piezaId));

            Assert.Equal("6,40 €", _createEncargoPO.GetTotalPrice());

            // Cambiamos a PLA Marfil
            _createEncargoPO.SelectMaterial(piezaId, "PLA Marfil");

            // Comprobamos el material y precio actualizados
            Assert.Equal(new[]
            {
                "Portalápices",
                "Herramientas y Accesorios",
                "PLA Marfil",
                "80",
                "1",
                "4,00 €",
                "4,00 €"
            },
            _createEncargoPO.GetEncargoLineData(piezaId));

            // Comprobamos que tambien se actualice el precio total
            Assert.Equal("4,00 €", _createEncargoPO.GetTotalPrice());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_20_InsufficientMaterialStock()
        {
            int idPortalapices =
                _listPiezasPO.GetPiezaIdByName("Portalápices");

            int idSoporteAuriculares =
                _listPiezasPO.GetPiezaIdByName("Soporte Auriculares");

            //añade ambas piezas
            _listPiezasPO.AddPieza(idPortalapices);
            _listPiezasPO.AddPieza(idSoporteAuriculares);

            _listPiezasPO.FinalizarEncargo();

            //selecciona el mismo material para las dos
            _createEncargoPO.SelectMaterial(idPortalapices, "PLA Marfil");
            _createEncargoPO.SelectMaterial(idSoporteAuriculares, "PLA Marfil");

            _createEncargoPO.FillEncargo(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                "Bizum",
                "Prueba de stock insuficiente");

            _createEncargoPO.SubmitEncargo();
            _createEncargoPO.ConfirmDialog();

            // Esperamos el regreso al listado y el aviso
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            wait.Until(d =>
                d.Url.Contains("listpiezas3dparaencargar") &&
                d.FindElements(By.Id("NoMaterialDisponible")).Any());

            string mensaje = _driver.FindElement(
                By.Id("NoMaterialDisponible")).Text;

            Assert.Equal(
            "No hay material suficiente para completar el encargo. Modifica las piezas o los materiales seleccionados.",mensaje);

            // Ambas piezas deben seguir en el carrito.
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(idPortalapices));
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(idSoporteAuriculares));
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_EI3D_21_TestExamenFiltrarYBorrar()
        {
            //1. filtro por nombre y obtengo Portalapices y compruebo que aparece en la lista de piezas
            _listPiezasPO.FilterPiezas("Portalápices", "");
            int portalapicesId = _listPiezasPO.GetPiezaIdByName("Portalápices");
            Assert.True(_listPiezasPO.CheckListOfPiezas(
                new List<string[]>
                {
                    new[] { "Portalápices", "Herramientas y Accesorios", "10", "PETG Azul", "80" }
                }));
            
            //2. añadir la pieza y compruebo que se haya añadido
            _listPiezasPO.AddPieza(portalapicesId);
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(portalapicesId));

            //3. filtrar por categoria
            _listPiezasPO.FilterPiezas("", "HerramientasYAccesorios");
            int soporteId = _listPiezasPO.GetPiezaIdByName("Soporte Auriculares");
            Assert.True(_listPiezasPO.CheckListOfPiezas(
            new List<string[]>
            {
                new[] { "Organizador de cables", "Herramientas y Accesorios", "10", "PLA Gris", "80" },
                new[] { "Portalápices", "Herramientas y Accesorios", "10", "PETG Azul", "80" },
                new[] { "Soporte Auriculares", "Herramientas y Accesorios", "15", "PLA Premium", "150" },
                new[] { "Soporte para móvil", "Herramientas y Accesorios", "10", "PETG Negro", "80" }
            }));

            //4. añade Soporte Auriculares por ejemplo y compruebo ambas en cola impresion
            _listPiezasPO.AddPieza(soporteId);
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(soporteId));
            Assert.True(_listPiezasPO.CheckPiezaEnCarrito(portalapicesId));

            //5. Finaliza, vuelve a seleccion piezas
            _listPiezasPO.FinalizarEncargo();
            _createEncargoPO.ModifyPiezas();
            //borrar la primera (portalapices) y continuar
            _listPiezasPO.RemovePieza(portalapicesId);
            _listPiezasPO.FinalizarEncargo();

            //finaliza la compra (rellena, manda encargo, y comprueba en los detalles que todo coincida)
            _createEncargoPO.FillEncargo(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                "Bizum",
                "Encargo de prueba UIT");

            _createEncargoPO.SubmitEncargo();
            _createEncargoPO.ConfirmDialog();

            Assert.True(_detailEncargoPO.CheckCustomerData(
                "Peter",
                "Jackson",
                "Calle Dulcinea 2",
                "600123456",
                "Bizum"));

            Assert.Equal(
                "Encargo de prueba UIT",
                _detailEncargoPO.GetDescription());
            
            Assert.True(_detailEncargoPO.CheckEncargoLines(
                new List<string[]>
                {
                    new[]
                    {
                        "Soporte Auriculares",
                        "PLA Premium",
                        "1",
                        "7,5 €",
                        "7,5 €"
                    }
                }));

            Assert.Equal(
                "7,5 €",
                _detailEncargoPO.GetTotalPrice());

        }
    }
}
