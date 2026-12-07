using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using AppForSEII.API.Controllers;
using AppForSEII.API.Models;
using AppForSEII.API.DTOs.AccesorioDTO;

namespace AppForSEII.UT.AccesorioController_test;

public class GetAccesoriosTest : AppForSEII4SqliteUT
{
    private Accesorio _accesorio1;
    private Accesorio _accesorio2;

    public GetAccesoriosTest()
    {
        _accesorio1 = new Accesorio("Boquilla Latón 0.4mm", CategoriaAccesorio.BOQUILLAS, "Ender 3", 10, 5.99m);
        _accesorio2 = new Accesorio("Base Vidrio Templado", CategoriaAccesorio.BASES_IMPRESION, "Universal", 5, 20.00m);

        _context.Accesorios.AddRange(_accesorio1, _accesorio2);
        _context.SaveChanges();
    }

    public static IEnumerable<object?[]> TestCasesFor_GetAccesoriosForPurchase()
    {
        var a1 = new AccesorioDTO(1, "Boquilla Latón 0.4mm", CategoriaAccesorio.BOQUILLAS, "Ender 3", 10, 5.99m);
        var a2 = new AccesorioDTO(2, "Base Vidrio Templado", CategoriaAccesorio.BASES_IMPRESION, "Universal", 5, 20.00m);

        var todos = new List<AccesorioDTO> { a1, a2 };
        var filtroNombre = new List<AccesorioDTO> { a1 };
        var filtroCategoria = new List<AccesorioDTO> { a2 };
        var filtroAmbos = new List<AccesorioDTO> { a1 };

        return new List<object?[]>
        {
            new object?[] { null, null, todos },
            new object?[] { "Boquilla", null, filtroNombre },
            new object?[] { null, CategoriaAccesorio.BASES_IMPRESION, filtroCategoria },
            new object?[] { "Boquilla", CategoriaAccesorio.BOQUILLAS, filtroAmbos }
        };
    }

    [Theory]
    [Trait("LevelTesting", "Unit Testing")]
    [MemberData(nameof(TestCasesFor_GetAccesoriosForPurchase))]
    public async Task GetAccesoriosForPurchase_Success_test(string? nombre, CategoriaAccesorio? categoria, List<AccesorioDTO> expectedDTOs)
    {
        // Arrange
        var mockLogger = new Mock<ILogger<AccesorioController>>();
        var controller = new AccesorioController(_context, mockLogger.Object);

        // Act
        var result = await controller.GetAccesoriosForPurchase(nombre, categoria);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualDTOs = Assert.IsType<List<AccesorioDTO>>(okResult.Value);
        Assert.Equal(expectedDTOs, actualDTOs);
    }

    [Fact]
    [Trait("LevelTesting", "Unit Testing")]
    public async Task GetAccesoriosForPurchase_NotFound_test()
    {
        // Arrange
        var mockLogger = new Mock<ILogger<AccesorioController>>();
        var controller = new AccesorioController(_context, mockLogger.Object);

        // Act
        var result = await controller.GetAccesoriosForPurchase("Inexistente", null);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }
}
