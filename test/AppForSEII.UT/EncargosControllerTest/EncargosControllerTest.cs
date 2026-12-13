using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.EncargoDTOs;
using AppForSEII.API.Models;
using System.Net;

namespace AppForSEII.UT.EncargosControllerTest
{
    public class CreateEncargoTest : AppForSEII4SqliteUT
    {
        public CreateEncargoTest()
        {
            Cliente clientePrueba = new Cliente("1", "Juan", "Perez", "juan@uclm.es", "Calle Mayor 1");
            _context.Users.Add(clientePrueba);
            // 1. Creamos el material y la pieza 3D usando tipos explícitos
            Material material = new Material("PLA", 0.05m, 5000.0m);
            Pieza3D pieza3D = new Pieza3D("Dragon Mini", "Miniatura detallada de un dragón", 45.5, 12, CategoriaPieza.MiniaturasYMaquetas);

            // 2. Creamos la relación en la tabla intermedia usando el constructor
            PiezaMaterial piezaMaterial = new PiezaMaterial(pieza3D, material);

            _context.Materiales.Add(material);
            _context.Piezas3D.Add(pieza3D);
            _context.PiezaMaterials.Add(piezaMaterial);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            var material = _context.Materiales.Single(m => m.Nombre == "PLA");

            var piezaAdicional = new Pieza3D(
                "Dragon Grande",
                "Otra miniatura de un dragón",
                40.0,
                12,
                CategoriaPieza.MiniaturasYMaquetas
            );

            _context.Piezas3D.Add(piezaAdicional);
            _context.PiezaMaterials.Add(new PiezaMaterial(piezaAdicional, material));
            _context.SaveChanges();

            var lineaCreateDto = new LineaEncargoDTO(2, 1, 1);//creamos el DTO de entrada para el encargo
            var lineaAdicionalDto = new LineaEncargoDTO(1, piezaAdicional.Id, material.Id);

            var encargoCreateDto = new EncargoCreateDTO(
                "Juan",
                "Perez",
                "Calle Mayor 1",
                "600123456",
                "Urgente",
                MetodoPago.TarjetaCredito,
                new List<LineaEncargoDTO> { lineaCreateDto, lineaAdicionalDto }
            );


            decimal precioUnidad = (decimal)45.5 * material.PrecioPorGramo;
            decimal subtotal = precioUnidad * 2;

            decimal precioUnidadAdicional = (decimal)40.0 * material.PrecioPorGramo;
            decimal subtotalAdicional = precioUnidadAdicional;

            decimal precioTotal = subtotal + subtotalAdicional;

            //preparamos el DTO de detalles esperado (Id = 1 por ser el primer registro guardado)
            var lineaDetailExpected = new LineaEncargoDTO("Dragon Mini", "PLA", 2, precioUnidad, subtotal, "Urgente");
            var lineaDetailAdicionalExpected = new LineaEncargoDTO("Dragon Grande", "PLA", 1, precioUnidadAdicional, subtotalAdicional, "Urgente");

            var expectedDetails = new EncargoDetailsDTO(
                1,
                DateTime.Now,
                "Juan",
                "Perez",
                "Calle Mayor 1",
                "600123456",
                MetodoPago.TarjetaCredito,
                "Urgente",
                precioTotal,
                new List<LineaEncargoDTO> { lineaDetailExpected, lineaDetailAdicionalExpected }
            );

            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            //primero verificamos que devuelve un codigo HTTP 201 (CreatedAtActionResult)
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);

            //luego obtenemos el objeto de los detalles devueltos
            var actualDetails = Assert.IsType<EncargoDetailsDTO>(createdResult.Value);


            //Comprobamos que los detalles devueltos coinciden con los esperados
            Assert.Equal(expectedDetails, actualDetails);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_InsufficientStock_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            var material = _context.Materiales.Single(m => m.Nombre == "PLA");
            var pieza = _context.Piezas3D.Single(p => p.Nombre == "Dragon Mini");

            material.StockGramos = 50m;
            await _context.SaveChangesAsync();

            var lineaCreateDto = new LineaEncargoDTO(2, pieza.Id, material.Id);

            var encargoCreateDto = new EncargoCreateDTO(
                "Juan",
                "Perez",
                "Calle Mayor 1",
                "600123456",
                "Urgente",
                MetodoPago.TarjetaCredito,
                new List<LineaEncargoDTO> { lineaCreateDto }
            );

            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            var conflictResult = Assert.IsType<ConflictObjectResult>(result);

            string mensajeEsperado =
                "No hay material suficiente de PLA. Se necesitan 91 g y solo quedan 50 g.";

            Assert.Equal(mensajeEsperado, Assert.IsType<string>(conflictResult.Value));
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_EmptyLines_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            // DTO de entrada con la lista de líneas vacía
            var encargoCreateDto = new EncargoCreateDTO(
                "Juan", 
                "Perez", 
                "Calle Mayor 1", 
                "600123456", 
                "Urgente", 
                MetodoPago.TarjetaCredito, 
                new List<LineaEncargoDTO>() 
            );

            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            //comprobamos que devuelve BadRequest con el mensaje de error esperado
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.True(problemDetails.Errors.ContainsKey("LineasEncargo"));
            Assert.Equal(
                new[] { "Debe incluir al menos una pieza para ser impresa." },
                problemDetails.Errors["LineasEncargo"]);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_PiezaOrMaterialNotFound_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            // DTO apuntando a Ids que no existen en la base de datos, 999 p.e.
            var lineaCreateDto = new LineaEncargoDTO(1, 999, 999);
            var encargoCreateDto = new EncargoCreateDTO(
                "Juan", 
                "Pérez", 
                "Calle Mayor 1", 
                "600123456", 
                "Urgente", 
                MetodoPago.TarjetaCredito, 
                new List<LineaEncargoDTO> {lineaCreateDto}
            );
            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            // Comprobamos que devuelve BadRequest informando de que no existe
            // Para el test de pieza/material no existente (CreateEncargo_PiezaOrMaterialNotFound_Error_test):
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.True(problemDetails.Errors.ContainsKey("LineasEncargo"));
            Assert.Equal(
                new[] { "La pieza o el material seleccionado no existen." },
                problemDetails.Errors["LineasEncargo"]);
                    
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_ClienteNotFound_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            var lineaCreateDto = new LineaEncargoDTO(1, 1, 1);
            
            var encargoCreateDto = new EncargoCreateDTO(
                "ClienteInexistente", 
                "ApellidoFalso", 
                "Calle Mayor", 
                "6213395686", 
                "Urgente", 
                MetodoPago.TarjetaCredito, 
                new List<LineaEncargoDTO> { lineaCreateDto }
            );

            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.True(problemDetails.Errors.ContainsKey("Cliente"));
            Assert.Equal(
                new[] { "El cliente especificado no existe." },
                problemDetails.Errors["Cliente"]);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateEncargo_InvalidMaterialForPiece_Error_test()
        {
            // Arrange
            var mock = new Mock<ILogger<EncargosController>>();
            ILogger<EncargosController> logger = mock.Object;

            var materialExtra = new Material("PETG", 0.08m, 3000.0m);
            _context.Materiales.Add(materialExtra);
            _context.SaveChanges();

            var lineaCreateDto = new LineaEncargoDTO(1, 1, materialExtra.Id);
            var encargoCreateDto = new EncargoCreateDTO(
                "Juan", 
                "Perez", 
                "Calle Mayor 1", 
                "600123456", 
                "Urgente", 
                MetodoPago.TarjetaCredito, 
                new List<LineaEncargoDTO> { lineaCreateDto }
            );

            var controller = new EncargosController(_context, logger);

            // Act
            var result = await controller.CreateEncargo(encargoCreateDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
            Assert.True(problemDetails.Errors.ContainsKey("LineasEncargo"));
            Assert.Equal(
                new[] { "El material no es válido para la pieza." },
                problemDetails.Errors["LineasEncargo"]);
        }
    }
}