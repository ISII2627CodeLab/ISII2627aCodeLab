using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios {
    public class UCComprarAccesorios_UIT : UC_UIT {

        public UCComprarAccesorios_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            listAccesorios = new ListAccesoriosParaComprar_PO(_driver, _output);
        }

        //datos de la base de datos de pruebas (SeedData.SeedAccesorios)
        //la aplicación fuerza la cultura española: los precios se escriben con coma ("5,99 €")
        private const int accesorio1Id = 1;
        private const string accesorio1Nombre = "Boquilla Latón 0.4mm";
        private const string accesorio1Precio = "5,99";

        private const int accesorio2Id = 2;
        private const string accesorio2Nombre = "Base Vidrio Templado";
        private const string accesorio2Precio = "20,00";

        private const int accesorio3Id = 3;
        private const string accesorio3Nombre = "Kit Limpieza Boquillas";
        private const string accesorio3Categoria = "Kits de limpieza";
        private const string accesorio3Compat = "Universal";
        private const string accesorio3Disponible = "15";
        private const string accesorio3Precio = "12,50";

        private const int accesorio4Id = 4;
        private const string accesorio4Nombre = "Espátula Metálica";
        private const string accesorio4Categoria = "Herramientas";
        private const string accesorio4Compat = "Universal";
        private const string accesorio4Disponible = "25";
        private const string accesorio4Precio = "7,50";

        //este accesorio no se compra en ningún test: su stock (8) no cambia entre ejecuciones
        private const int accesorio5Id = 5;
        private const string accesorio5Nombre = "Tubo PTFE Capricorn";
        private const string accesorio5Categoria = "Repuestos";
        private const string accesorio5Compat = "Bowden 1.75mm";
        private const string accesorio5Disponible = "8";
        private const int accesorio5Stock = 8;
        private const string accesorio5Precio = "14,99";

        // datos del cliente
        private const string nombre = "Elena";
        private const string apellidos = "Navarro Martínez";
        private const string direccion = "Calle Cervantes 1";
        private const string telefono = "600123456";


        private ListAccesoriosParaComprar_PO listAccesorios;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForComprarAccesorios_UIT() {
            Precondition_perform_login();
            //esperamos a que la página termine de cargar después del login (Blazor vuelve a pintar el menú)
            System.Threading.Thread.Sleep(3000);
            // TODO: id del enlace del menú principal (NavMenu.razor) hacia "Comprar accesorios"
            listAccesorios.WaitForBeingVisible(By.Id("CompraAccesorios"));
            _driver.FindElement(By.Id("CompraAccesorios")).Click();
            //esperamos a que la página de comprar accesorios termine de cargar
            System.Threading.Thread.Sleep(2000);
        }

        //UC4_1, UC4_2 y UC4_3: flujo básico con cada método de pago
        [Theory]
        [InlineData("Tarjeta de crédito", "TarjetaCredito")]
        [InlineData("PayPal", "Paypal")]
        [InlineData("Bizum", "Bizum")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_1_2_3_FlujoBasico(string metodoPago, string metodoPagoEnDetalle) {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);
            var detailCompra = new DetailCompraAccesorios_PO(_driver, _output);
            var accesoriosEsperados = new List<string[]> {
                new string[] { accesorio1Nombre, "1", accesorio1Precio + " €", accesorio1Precio + " €" }, };

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id });
            listAccesorios.FinalizarCompra();
            createCompra.RellenarDatosCompra(nombre, apellidos, direccion, telefono, metodoPago);
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(detailCompra.CheckDetalleCompra(nombre + " " + apellidos, direccion, telefono,
                metodoPagoEnDetalle, DateTime.Now, accesorio1Precio + " €"),
                "Error: el detalle de la compra no es el esperado");
            Assert.True(detailCompra.CheckListaAccesoriosComprados(accesoriosEsperados),
                "Error: los accesorios comprados no son los esperados");
        }

        //UC4_4, UC4_5 y UC4_6: AF 2.2 filtros por nombre, por categoría y por ambos
        [Theory]
        [InlineData(accesorio3Nombre, accesorio3Categoria, accesorio3Compat, accesorio3Disponible, accesorio3Precio, "Kit", "")]
        [InlineData(accesorio4Nombre, accesorio4Categoria, accesorio4Compat, accesorio4Disponible, accesorio4Precio, "", "Herramientas")]
        [InlineData(accesorio5Nombre, accesorio5Categoria, accesorio5Compat, accesorio5Disponible, accesorio5Precio, "Tubo", "Repuestos")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_4_5_6_AF2_2_FiltrarAccesorios(string nombreAcc, string categoria, string compat,
            string disponible, string precio, string filtroNombre, string filtroCategoria) {
            //Arrange
            var accesoriosEsperados = new List<string[]> {
                new string[] { nombreAcc, categoria, compat, disponible, precio + " €" }, };

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.FiltrarAccesorios(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(listAccesorios.CheckListaAccesorios(accesoriosEsperados));
        }

        //UC4_7 y UC4_8: AF 2.1 no hay accesorios
        [Theory]
        [InlineData("Taladro", "")]
        [InlineData("Boquilla", "Herramientas")]   //existen boquillas y herramientas, pero ninguna a la vez
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_7_8_AF2_1_NoHayAccesorios(string filtroNombre, string filtroCategoria) {
            //Arrange
            var mensajeEsperado = "No existen accesorios disponibles con stock para los criterios seleccionados.";

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.FiltrarAccesorios(filtroNombre, filtroCategoria);

            //Assert
            Assert.True(listAccesorios.CheckMensajeNoHayAccesorios(mensajeEsperado),
                $"No se muestra el mensaje: {mensajeEsperado}");
        }

        //UC4_9: AF 3.1 cantidad superior al stock
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_9_AF3_1_CantidadSuperiorAlStock() {
            //Arrange
            var mensajeEsperado = $"Cantidad máxima disponible: {accesorio5Stock}";

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio5Id });
            listAccesorios.CambiarCantidad(accesorio5Id, accesorio5Stock + 1);

            //Assert
            Assert.True(listAccesorios.CheckMensajeStock(mensajeEsperado),
                $"No se muestra el mensaje: {mensajeEsperado}");
        }

        //UC4_10: AF 4 carrito vacío
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_10_AF4_CarritoVacio() {
            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id });
            listAccesorios.QuitarAccesorioDelCarrito(accesorio1Id);

            //Assert
            Assert.True(listAccesorios.CheckFinalizarDesactivado(), "El botón Finalizar compra debería estar desactivado");
        }

        //UC4_11, UC4_12, UC4_13 y UC4_14: AF 7.1 datos obligatorios
        [Theory]
        [InlineData("", apellidos, direccion, telefono, "The NombreCliente field is required.")]
        [InlineData(nombre, "", direccion, telefono, "The ApellidosCliente field is required.")]
        [InlineData(nombre, apellidos, "", telefono, "The DireccionEnvio field is required.")]
        [InlineData(nombre, apellidos, direccion, "", "The NumeroTelefono field is required.")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_11_12_13_14_AF7_1_DatosObligatorios(string nombreCliente, string apellidosCliente,
            string direccionEnvio, string telefonoCliente, string errorEsperado) {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id });
            listAccesorios.FinalizarCompra();
            createCompra.RellenarDatosCompra(nombreCliente, apellidosCliente, direccionEnvio, telefonoCliente, "Tarjeta de crédito");
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(createCompra.CheckValidationError(errorEsperado), $"Error esperado: {errorEsperado}");
        }

        //UC4_15: AF 7.2 modificar accesorios sin perder datos
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_15_AF7_2_ModificarAccesorios() {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);
            var accesoriosEsperados = new List<string[]> { new string[] { accesorio1Nombre }, };

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id, accesorio2Id });
            listAccesorios.FinalizarCompra();
            createCompra.RellenarDatosCompra(nombre, "", "", "", "Tarjeta de crédito");
            createCompra.PulsarModificarAccesorios();
            listAccesorios.QuitarAccesorioDelCarrito(accesorio2Id);
            listAccesorios.FinalizarCompra();

            //Assert
            Assert.True(createCompra.CheckListaAccesoriosSeleccionados(accesoriosEsperados), "La lista de accesorios no es la esperada");
            Assert.True(createCompra.CheckPrecioTotal(accesorio1Precio + " €"), "El precio total no es el esperado");
            Assert.True(createCompra.CheckNombreCliente(nombre), "El nombre introducido se ha perdido");
        }

        //UC4_16: AF 5 cambiar la cantidad de un accesorio
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_16_AF5_CambiarCantidad() {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);
            var es = new System.Globalization.CultureInfo("es-ES");
            var subtotal = (2 * decimal.Parse(accesorio1Precio, es)).ToString("F2", es) + " €";

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id });
            listAccesorios.FinalizarCompra();
            System.Threading.Thread.Sleep(500);
            createCompra.CambiarCantidad(accesorio1Id, 2);
            System.Threading.Thread.Sleep(500);

            //Assert
            Assert.True(createCompra.CheckSubtotal(accesorio1Id, subtotal), "El subtotal no es el esperado");
            Assert.True(createCompra.CheckPrecioTotal(subtotal), "El precio total no es el esperado");
        }

        //UC4_17: AF 5 cambiar la cantidad de varios accesorios
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC4_17_AF5_CambiarCantidadVariosAccesorios() {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);
            var inv = new System.Globalization.CultureInfo("es-ES");
            var sub1 = 2 * decimal.Parse(accesorio1Precio, inv);
            var sub2 = 3 * decimal.Parse(accesorio2Precio, inv);

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id, accesorio2Id });
            listAccesorios.FinalizarCompra();
            System.Threading.Thread.Sleep(500);
            createCompra.CambiarCantidad(accesorio1Id, 2);
            System.Threading.Thread.Sleep(500);
            createCompra.CambiarCantidad(accesorio2Id, 3);
            System.Threading.Thread.Sleep(500);

            //Assert
            Assert.True(createCompra.CheckSubtotal(accesorio1Id, sub1.ToString("F2", inv) + " €"), "El subtotal del accesorio 1 no es el esperado");
            Assert.True(createCompra.CheckSubtotal(accesorio2Id, sub2.ToString("F2", inv) + " €"), "El subtotal del accesorio 2 no es el esperado");
            Assert.True(createCompra.CheckPrecioTotal((sub1 + sub2).ToString("F2", inv) + " €"), "El precio total no es el esperado");
        }
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void examen() {
            //Arrange
            var createCompra = new CreateCompraAccesorios_PO(_driver, _output);
            var detailCompra = new DetailCompraAccesorios_PO(_driver, _output);
            var accesoriosEsperados = new List<string[]> {
                new string[] { accesorio4Nombre, "2", accesorio4Precio + " €", "15,00 €" },
                new string[] { accesorio1Nombre, "1", accesorio1Precio + " €", accesorio1Precio + " €" }, };

            //Act
            InitialStepsForComprarAccesorios_UIT();
            listAccesorios.FiltrarAccesorios("", "Herramientas");
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio4Id });
            listAccesorios.CambiarCantidad(accesorio4Id, 2);
            listAccesorios.FiltrarAccesorios("Boquilla", "");
            listAccesorios.SeleccionarAccesorios(new List<int> { accesorio1Id });
            listAccesorios.FinalizarCompra();
            createCompra.RellenarDatosCompra(nombre, apellidos, direccion, telefono, "Tarjeta de crédito");
            createCompra.PulsarConfirmarYPagar();

            //Assert
            Assert.True(detailCompra.CheckDetalleCompra(nombre + " " + apellidos, direccion, telefono,
                "TarjetaCredito", DateTime.Now, "20,99 €"),
                "El detalle de la compra no es el esperado");
            Assert.True(detailCompra.CheckListaAccesoriosComprados(accesoriosEsperados),
                "Los accesorios comprados no son los esperados");
        }
    }
}
