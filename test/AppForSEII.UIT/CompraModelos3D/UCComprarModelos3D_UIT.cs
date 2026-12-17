using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class UCComprarModelos3D_UIT : UC_UIT {

        public UCComprarModelos3D_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listModelos = new ListModelos3DParaComprar_PO(_driver, _output);
        }

        //datos de la base de datos de pruebas (SeedData)
        private const int modelo1Id = 1;
        private const string modelo1Nombre = "Robot";
        private const string modelo1Categoria = "Personajes";
        private const string modelo1Formato = "OBJ";
        private const string modelo1Precio = "15";

        private const int modelo2Id = 2;
        private const string modelo2Nombre = "Dragon de fuego";
        private const string modelo2Categoria = "Personajes";
        private const string modelo2Formato = "STL";
        private const string modelo2Precio = "10";

        private const string modelo3Nombre = "Jarron moderno";
        private const string modelo3Categoria = "Decoración";
        private const string modelo3Formato = "TresMF";
        private const string modelo3Precio = "25";

        private const int modelo4Id = 4; //Llavero, con la Licencia Temporal

        private const string licencia = "Licencia Estándar";

        //datos del cliente
        private const string nombre = "Elena";
        private const string apellidos = "Navarro Martínez";
        private const string direccion = "Calle Cervantes 1";
        private const string descripcion = "Para imprimir en clase";
        private const string correo = "elena@uclm.es";

        private ListModelos3DParaComprar_PO listModelos;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForComprarModelos3D_UIT() {
            Precondition_perform_login();
            //esperamos a que la página termine de cargar después del login (Blazor vuelve a pintar el menú)
            System.Threading.Thread.Sleep(3000);
            listModelos.WaitForBeingVisible(By.Id("CompraModelos3D"));
            _driver.FindElement(By.Id("CompraModelos3D")).Click();
            //esperamos a que la página de comprar modelos 3D termine de cargar
            System.Threading.Thread.Sleep(2000);
        }

        //UC3_1 y UC3_2
        [Theory]
        [InlineData("Tarjeta de crédito")]
        [InlineData("PayPal")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_1_2_FlujoBasico(string metodoPago) {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);
            var detailCompra = new DetailCompraModelo3D_PO(_driver, _output);
            var modelosEsperados = new List<string[]> {
                new string[] { modelo1Nombre, modelo1Categoria, modelo1Formato, modelo1Precio + " €" }, };

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id });
            listModelos.ComprarModelos();
            createCompra.RellenarDatosCompra(nombre, apellidos, direccion, metodoPago, descripcion);
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(detailCompra.CheckDetalleCompra(nombre + " " + apellidos, correo, descripcion,
                DateTime.Now, modelo1Precio + " €"), "Error: el detalle de la compra no es el esperado");
            Assert.True(detailCompra.CheckListaModelosComprados(modelosEsperados),
                "Error: los modelos comprados no son los esperados");
        }

        //UC3_3, UC3_4 y UC3_5
        [Theory]
        [InlineData(modelo1Nombre, modelo1Categoria, modelo1Formato, modelo1Precio, "Rob", "")]
        [InlineData(modelo3Nombre, modelo3Categoria, modelo3Formato, modelo3Precio, "", "Decoración")]
        [InlineData(modelo2Nombre, modelo2Categoria, modelo2Formato, modelo2Precio, "Dragon", "Personajes")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_3_4_5_AF2_1_FiltrarModelos(string nombreModelo, string categoria, string formato,
            string precio, string filtroNombre, string filtroCategoria) {
            //Arrange
            var modelosEsperados = new List<string[]> {
                new string[] { nombreModelo, categoria, formato, precio + " €", licencia }, };

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.FiltrarModelos(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(listModelos.CheckListaModelos(modelosEsperados));
        }

        //UC3_6 y UC3_7
        [Theory]
        [InlineData("Avion", "")]
        [InlineData("", "Joyería")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_6_7_AF2_2_NoHayModelos(string filtroNombre, string filtroCategoria) {
            //Arrange
            var mensajeEsperado = "No existen modelos 3D disponibles con los criterios seleccionados.";

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.FiltrarModelos(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(listModelos.CheckMensajeNoHayModelos(mensajeEsperado),
                $"No se muestra el mensaje: {mensajeEsperado}");
        }

        //UC3_8
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_8_AF5_CarritoVacio() {
            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id });
            listModelos.QuitarModeloDelCarrito(modelo1Id);

            //Assert
            Assert.True(listModelos.CheckComprarDesactivado(), "El botón Comprar modelos 3D debería estar desactivado");
        }

        //UC3_9, UC3_10 y UC3_11
        [Theory]
        [InlineData("", apellidos, direccion, "The NombreCliente field is required.")]
        [InlineData(nombre, "", direccion, "The ApellidosCliente field is required.")]
        [InlineData(nombre, apellidos, "", "The DireccionFacturacion field is required.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_9_10_11_AF7_1_DatosObligatorios(string nombreCliente, string apellidosCliente,
            string direccionFacturacion, string errorEsperado) {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id });
            listModelos.ComprarModelos();
            createCompra.RellenarDatosCompra(nombreCliente, apellidosCliente, direccionFacturacion, "Tarjeta de crédito", "");
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(createCompra.CheckValidationError(errorEsperado), $"Error esperado: {errorEsperado}");
        }

        //UC3_12
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_12_AF7_2_ModificarModelos() {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);
            var modelosEsperados = new List<string[]> { new string[] { modelo1Nombre, modelo1Categoria }, };

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id, modelo2Id });
            listModelos.ComprarModelos();
            createCompra.RellenarDatosCompra(nombre, "", "", "Tarjeta de crédito", "");
            createCompra.PulsarModificarModelos();
            listModelos.QuitarModeloDelCarrito(modelo2Id);
            listModelos.ComprarModelos();

            //Assert
            Assert.True(createCompra.CheckListaModelosSeleccionados(modelosEsperados), "La lista de modelos no es la esperada");
            Assert.True(createCompra.CheckPrecioTotal(modelo1Precio + " €"), "El precio total no es el esperado");
            Assert.True(createCompra.CheckNombreCliente(nombre), "El nombre introducido se ha perdido");
        }

        //UC3_13
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_13_AF7_3_CambiarLicencias() {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id });
            listModelos.ComprarModelos();
            createCompra.CambiarLicencias(modelo1Id, 2);

            //Assert: 15 € x 2 licencias = 30 €
            Assert.True(createCompra.CheckSubtotal(modelo1Id, "30 €"), "El subtotal no es el esperado");
            Assert.True(createCompra.CheckPrecioTotal("30 €"), "El precio total no es el esperado");
        }

        //UC3_14
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_14_AF7_3_CambiarLicenciasVariosModelos() {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo1Id, modelo2Id });
            listModelos.ComprarModelos();
            createCompra.CambiarLicencias(modelo1Id, 2);
            createCompra.CambiarLicencias(modelo2Id, 3);

            //Assert: Robot 15 € x 2 = 30 €, Dragon de fuego 10 € x 3 = 30 €, total 60 €
            Assert.True(createCompra.CheckSubtotal(modelo1Id, "30 €"), "El subtotal del Robot no es el esperado");
            Assert.True(createCompra.CheckSubtotal(modelo2Id, "30 €"), "El subtotal del Dragon de fuego no es el esperado");
            Assert.True(createCompra.CheckPrecioTotal("60 €"), "El precio total no es el esperado");
        }

        //UC3_15
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_15_AF7_4_AvisoLicencia() {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);
            var avisoEsperado = "¡Atención! Esta licencia caduca en menos de un mes.";

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.SeleccionarModelos(new List<int> { modelo4Id });
            listModelos.ComprarModelos();

            //Assert
            Assert.True(createCompra.CheckAvisoLicencia(modelo4Id, avisoEsperado), "No se muestra el aviso de la licencia");
        }

        //EXAMEN
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]

        public void UC3_examen()
        {
            //Arrange
            var createCompra = new CreateCompraModelo3D_PO(_driver, _output);
            var detailCompra = new DetailCompraModelo3D_PO(_driver, _output);
            var modelosEsperados = new List<string[]> {
                new string[] { modelo2Nombre, modelo2Categoria, modelo2Formato, modelo2Precio + " €" }, };

            //Act
            InitialStepsForComprarModelos3D_UIT();
            listModelos.FiltrarModelos("Robot", "");
            listModelos.SeleccionarModelos(new List<int> { modelo1Id });
            listModelos.FiltrarModelos("", "Personajes");
            listModelos.SeleccionarModelos(new List<int> { modelo2Id });
            listModelos.ComprarModelos();
            createCompra.RellenarDatosCompra(nombre, apellidos, direccion, "Tarjeta de crédito", "COMPRADO");
            createCompra.PulsarModificarModelos();
            listModelos.QuitarModeloDelCarrito(modelo1Id);
            listModelos.ComprarModelos();
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(detailCompra.CheckListaModelosComprados(modelosEsperados),
                "Error: los modelos comprados no son los esperados");


        }
    }
}