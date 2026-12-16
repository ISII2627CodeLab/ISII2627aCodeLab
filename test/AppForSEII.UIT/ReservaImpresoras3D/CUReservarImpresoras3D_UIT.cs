using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AppForSEII.UIT.Shared;
using Xunit;
using Xunit.Abstractions;

namespace AppForSEII.UIT.ReservaImpresoras3D
{
    public class CUReservarImpresoras3D_UIT : UC_UIT
    {
        private readonly SelectImpresorasForReserva_PO _selectPO;
        private readonly CreateReservas_PO _createPO;
        private readonly DetailReserva_PO _detailPO;

        // Datos alineados con BD / SeedData (sin IDs fijos autogenerados)
        private const string impresora1Nombre = "crusa";
        private const string impresora1Modelo = "CR-10";
        private const string impresora1Tipo = "Filamento";
        private const string impresora1Descripcion = "Impresora 3D de gran formato con una superficie de impresión de 300 x 300 x 400 mm. Ideal para proyectos grandes y detallados.";
        private const string impresora1PrecioKWh = "0,15 €";
        private const string impresora1PrecioReserva = "10,00 €";

        private const string impresora2Nombre = "Elegoo Mars 2 Pro";
        private const string impresora2Modelo = "Elegoo Mars 2 Pro";

        private const string clienteEmail = "elena@uclm.es";
        private const string clientePassword = "Password1234%";
        private const string clienteNombre = "Elena";
        private const string clienteApellidos = "Navarro Martínez";
        private const string clienteDireccion = "Calle Cervantes 1";

        public CUReservarImpresoras3D_UIT(ITestOutputHelper output) : base(output)
        {
            _selectPO = new SelectImpresorasForReserva_PO(_driver, _output);
            _createPO = new CreateReservas_PO(_driver, _output);
            _detailPO = new DetailReserva_PO(_driver, _output);
        }

        private void Precondition_perform_login()
        {
            Perform_login(clienteEmail, clientePassword);
        }

        private void InitialStepsForReservarImpresoras()
        {
            Precondition_perform_login();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));

            // 1. Esperar a que el login termine (ya no estamos en la pagina de login)
            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));

            // 2. Ir a Reservar Impresoras
            wait.Until(driver =>
            {
                try
                {
                    var link = driver.FindElement(By.Id("ReservarImpresoras"));
                    if (!link.Displayed || !link.Enabled)
                        return false;

                    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", link);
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
                catch (UnknownErrorException ex) when (ex.Message.Contains("Node with given id does not belong to the document", StringComparison.OrdinalIgnoreCase)
                                                    || ex.Message.Contains("stale", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            });

            // 3. Esperar a que cargue la pantalla de seleccion
            wait.Until(d => d.Url.Contains("selectimpresorasforreserva", StringComparison.OrdinalIgnoreCase)
                            && d.FindElements(By.Id("inputNombre")).Any(e => e.Displayed));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_1_ReservaValida_TarjetaCredito()
        {
            InitialStepsForReservarImpresoras();
            var expectedLines = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, impresora1Tipo, "UnaHora", impresora1PrecioReserva, impresora1PrecioReserva }
            };

            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();
            _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "TarjetaCredito");
            _createPO.PressConfirmarReserva();

            Assert.True(_detailPO.CheckReservaDetail($"{clienteNombre} {clienteApellidos}", clienteDireccion, "TarjetaCredito", impresora1PrecioReserva));
            Assert.True(_detailPO.CheckListOfReservedImpresoras(expectedLines));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_2_ReservaValida_PayPal()
        {
            InitialStepsForReservarImpresoras();
            var expectedLines = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, impresora1Tipo, "UnaHora", impresora1PrecioReserva, impresora1PrecioReserva }
            };

            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();
            _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Paypal");
            _createPO.PressConfirmarReserva();

            Assert.True(_detailPO.CheckReservaDetail($"{clienteNombre} {clienteApellidos}", clienteDireccion, "Paypal", impresora1PrecioReserva));
            Assert.True(_detailPO.CheckListOfReservedImpresoras(expectedLines));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_3_ReservaValida_Bizum()
        {
            InitialStepsForReservarImpresoras();
            var expectedLines = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, impresora1Tipo, "UnaHora", impresora1PrecioReserva, impresora1PrecioReserva }
            };

            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();
            _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "Bizum");
            _createPO.PressConfirmarReserva();

            Assert.True(_detailPO.CheckReservaDetail($"{clienteNombre} {clienteApellidos}", clienteDireccion, "Bizum", impresora1PrecioReserva));
            Assert.True(_detailPO.CheckListOfReservedImpresoras(expectedLines));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_4_CatalogoSinImpresorasDisponibles()
        {
            // Precondicion: BD sin impresoras 3D. Se restauran al terminar.
            DbHelper.VaciarImpresoras();
            try
            {
                InitialStepsForReservarImpresoras();

                Assert.True(_selectPO.CheckMessageError("No hay impresoras disponibles"));
            }
            finally
            {
                DbHelper.RestaurarImpresoras();
            }
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_5_FiltradoPorNombre()
        {
            InitialStepsForReservarImpresoras();
            var expectedImpresoras = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, impresora1Tipo, impresora1Descripcion, impresora1PrecioKWh, impresora1PrecioReserva }
            };

            _selectPO.SearchImpresoras(impresora1Nombre, "");

            Assert.True(_selectPO.CheckListOfImpresoras(expectedImpresoras));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_6_FiltradoPorTipo_Filamento()
        {
            InitialStepsForReservarImpresoras();

            _selectPO.SearchImpresoras("", "Filamento");

            Assert.True(_selectPO.CheckAllImpresorasAreOfType("Filamento"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_7_FiltradoPorTipo_Resina()
        {
            InitialStepsForReservarImpresoras();

            _selectPO.SearchImpresoras("", "Resina");

            Assert.True(_selectPO.CheckAllImpresorasAreOfType("Resina"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_8_FiltradoPorTipo_Polimero()
        {
            InitialStepsForReservarImpresoras();

            _selectPO.SearchImpresoras("", "Polimero");

            Assert.True(_selectPO.CheckAllImpresorasAreOfType("Polimero"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_9_FiltradoSinCoincidencias()
        {
            InitialStepsForReservarImpresoras();

            _selectPO.SearchImpresoras("ImpresoraInexistenteXYZ", "");

            Assert.True(_selectPO.CheckMessageError("No hay impresoras disponibles"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_10_CarritoVacioBotonDeshabilitado()
        {
            InitialStepsForReservarImpresoras();

            Assert.True(_selectPO.CheckReservarButtonNotAvailable());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_11_NombreObligatorio()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.FillInReservaInfo("", clienteApellidos, clienteDireccion, "TarjetaCredito");
            _createPO.PressConfirmarReserva();

            Assert.True(_createPO.CheckValidationError("NombreCliente"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_12_ApellidosObligatorios()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.FillInReservaInfo(clienteNombre, "", clienteDireccion, "TarjetaCredito");
            _createPO.PressConfirmarReserva();

            Assert.True(_createPO.CheckValidationError("ApellidosCliente"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_13_DireccionFacturacionObligatoria()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, "", "TarjetaCredito");
            _createPO.PressConfirmarReserva();

            Assert.True(_createPO.CheckValidationError("DireccionFacturacion"));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_14_ModificacionImpresorasSeleccionadas()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.AddImpresoraByName(impresora2Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.RemoveImpresora(impresora2Nombre);

            var expected = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, "UnaHora", impresora1PrecioReserva, impresora1PrecioReserva }
            };
            Assert.True(_createPO.CheckListOfSelectedImpresoras(expected));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_15_ModificacionTiempoReserva()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.ChangeTiempoReserva(impresora1Nombre, "TresHoras");

            var expected = new List<string[]>
            {
                new string[] { impresora1Nombre, impresora1Modelo, "TresHoras", impresora1PrecioReserva, "30,00 €" }
            };
            Assert.True(_createPO.CheckListOfSelectedImpresoras(expected));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_16_ImpresoraNoDisponibleAlConfirmar()
        {
            const string nombreTemporal = "ImpresoraTemporalTC16";
            int idTemporal = DbHelper.InsertImpresoraTemporal(nombreTemporal);
            try
            {
                InitialStepsForReservarImpresoras();
                _selectPO.AddImpresoraByName(nombreTemporal);
                _selectPO.ClickReservarImpresoras();
                _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "TarjetaCredito");

                DbHelper.DeleteImpresora(nombreTemporal);

                _createPO.PressConfirmarReserva();
                Assert.True(_createPO.CheckApiError($"La impresora con ID {idTemporal} no existe."));
            }
            finally
            {
                DbHelper.DeleteImpresora(nombreTemporal);
            }
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_17_ClienteNoExistenteEnSistema()
        {
            InitialStepsForReservarImpresoras();
            _selectPO.AddImpresoraByName(impresora1Nombre);
            _selectPO.ClickReservarImpresoras();

            _createPO.FillInReservaInfo("ClienteNoExiste", "ApellidoNoExiste", clienteDireccion, "TarjetaCredito");
            _createPO.PressConfirmarReserva();

            Assert.True(_createPO.CheckApiError("El cliente no existe."));
        }
        //nueva funcion examen
       [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void TC_18_FiltrarTipoYNombre()
        {
            DbHelper.PrepararEstadoTC18();
            try
            {
                InitialStepsForReservarImpresoras();

                // 1 y 2) Filtra por tipo y añade una impresora de las que devuelva
                _selectPO.SearchImpresoras("", impresora1Tipo);
                _selectPO.AddImpresoraByName(impresora1Nombre);

                // 3 y 4) Filtra por nombre y añade una nueva impresora distinta a la anterior
                _selectPO.SearchImpresoras(impresora2Nombre, "");
                _selectPO.AddImpresoraByName(impresora2Nombre);

                // 5) Pulsa Reservar Impresoras, vuelve a la selección y elimina la primera impresora añadida
                _selectPO.ClickReservarImpresoras();
                _createPO.PressModifyImpresoras();
                _selectPO.QuitarImpresoraPorNombre(impresora1Nombre);

                // 5) Continúa hasta el final del Flujo Básico para realizar la reserva
                _selectPO.ClickReservarImpresoras();
                _createPO.FillInReservaInfo(clienteNombre, clienteApellidos, clienteDireccion, "TarjetaCredito");
                _createPO.PressConfirmarReserva();

                var expectedLines = new List<string[]>
                {
                    new string[] { impresora2Nombre, impresora2Modelo, "Resina", "UnaHora", "12,00 €", "12,00 €" }
                };

                Assert.True(_detailPO.CheckReservaDetail($"{clienteNombre} {clienteApellidos}", clienteDireccion, "TarjetaCredito", "12,00 €"));
                Assert.True(_detailPO.CheckListOfReservedImpresoras(expectedLines));
            }
            finally
            {
                DbHelper.RestaurarImpresoras();
            }
        }
    }
}