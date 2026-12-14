using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ApplicationUserDTOs.Impresoras3DDTOs;
using AppForSEII.API.Models;

namespace AppForSEII.UT.ReservaControllerTest
{
    public class ReservarControllerTest : AppForSEII4SqliteUT
    {
        private readonly Impresora3D _impresora3D;

        public ReservarControllerTest()
        {
            _impresora3D = new Impresora3D("Prusa MK4", "MK4", TipoImpresora.Filamento, "Impresora de hilo rápido", 0.20m, 5.0m);
            var cliente = new Cliente("1", "Juan", "Pérez", "juan.perez@uclm.es", "Calle Mayor 1");

            _context.Impresoras3Ds.Add(_impresora3D);
            _context.Users.Add(cliente);
            _context.SaveChanges();
        }

        //ejercicio examen reservarImpreosras3D
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateReserva_DireccionEmpiezaPorCBarra_Error_test()
        {
        // Arrange
        var mock = new Mock<ILogger<ReservaController>>();
         ILogger<ReservaController> logger = mock.Object;

         var lineaCreateDto = new LineaReservaDTO(_impresora3D.Id, TiempoReserva.UnaHora);
        var reservaCreateDto = new ReservaDTO("Juan","Pérez","C/ Mayor 5, Albacete",MetodoPago.TarjetaCredito,new List<LineaReservaDTO> { lineaCreateDto }
        );

        var controller = new ReservaController(_context, logger);

        // Act
        var result = await controller.CreateReserva(reservaCreateDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var errorMessage = Assert.IsType<string>(badRequestResult.Value);
        Assert.Equal("¡Error! La dirección de facturación no puede contener abreviaturas", errorMessage);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateReserva_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaController>>();
            ILogger<ReservaController> logger = mock.Object;

            var lineaCreateDto = new LineaReservaDTO(_impresora3D.Id, TiempoReserva.UnaHora);
            var reservaCreateDto = new ReservaDTO(
                "Juan",
                "Pérez",
                "Calle Mayor 1",
                MetodoPago.TarjetaCredito,
                new List<LineaReservaDTO> { lineaCreateDto }
            );

            

            decimal subtotal = 5.0m * 1; // factorTiempo = (int)UnaHora + 1 = 1

            var lineaExpected = new LineaReservaDTO(
                _impresora3D.Id,
                "Prusa MK4",
                "MK4",
                TipoImpresora.Filamento.ToString(),
                "Impresora de hilo rápido",
                TiempoReserva.UnaHora,
                0.20m,
                5.0m,
                subtotal
            );

            var controller = new ReservaController(_context, logger);

            // Act
            var result = await controller.CreateReserva(reservaCreateDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var actualDetails = Assert.IsType<ReservaDetailDTO>(createdResult.Value);

            // La fecha la asigna el modelo (DateTime.Now), por eso se toma de la reserva guardada
            var fechaReservaReal = _context.ReservaImpresoras.First().FechaReserva;

            var expectedDetails = new ReservaDetailDTO(
                1,
                fechaReservaReal,
                "Juan",
                "Pérez",
                "Calle Mayor 1",
                subtotal,
                MetodoPago.TarjetaCredito,
                new List<LineaReservaDTO> { lineaExpected }
            );

            Assert.Equal(expectedDetails, actualDetails);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateReserva_EmptyLines_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaController>>();
            ILogger<ReservaController> logger = mock.Object;

            var reservaCreateDto = new ReservaDTO(
                "Juan",
                "Pérez",
                "Calle Mayor 1",
                MetodoPago.TarjetaCredito,
                new List<LineaReservaDTO>()
            );

            var controller = new ReservaController(_context, logger);

            // Act
            var result = await controller.CreateReserva(reservaCreateDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errorMessage = Assert.IsType<string>(badRequestResult.Value);
            Assert.Equal("La reserva debe contener al menos una impresora.", errorMessage);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateReserva_ImpresoraNotFound_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaController>>();
            ILogger<ReservaController> logger = mock.Object;

            var lineaCreateDto = new LineaReservaDTO(999, TiempoReserva.UnaHora);
            var reservaCreateDto = new ReservaDTO(
                "Juan",
                "Pérez",
                "Calle Mayor 1",
                MetodoPago.TarjetaCredito,
                new List<LineaReservaDTO> { lineaCreateDto }
            );

            var controller = new ReservaController(_context, logger);

            // Act
            var result = await controller.CreateReserva(reservaCreateDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errorMessage = Assert.IsType<string>(badRequestResult.Value);
            Assert.Equal("La impresora con ID 999 no existe.", errorMessage);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateReserva_ClienteNotFound_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaController>>();
            ILogger<ReservaController> logger = mock.Object;

            var lineaCreateDto = new LineaReservaDTO(_impresora3D.Id, TiempoReserva.UnaHora);
            var reservaCreateDto = new ReservaDTO(
                "Jo",
                "Pérez",
                "Calle Mayor 1",
                MetodoPago.TarjetaCredito,
                new List<LineaReservaDTO> { lineaCreateDto }
            );

            var controller = new ReservaController(_context, logger);

            // Act
            var result = await controller.CreateReserva(reservaCreateDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            var errorMessage = Assert.IsType<string>(badRequestResult.Value);
            Assert.Equal("El cliente no existe.", errorMessage);
        }
    }
}