using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppForSEII.API.Data;
using AppForSEII.API.DTOs.AccesorioDTO;
using AppForSEII.API.Models;

namespace AppForSEII.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccesorioController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AccesorioController> _logger;

    public AccesorioController(ApplicationDbContext context, ILogger<AccesorioController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // 1. SELECT - GET: GetAccesoriosForPurchase
    /// Consulta y filtra el catálogo de accesorios disponibles para comprar.
    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(IList<AccesorioDTO>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> GetAccesoriosForPurchase(string? nombre, CategoriaAccesorio? categoria)
    {
        var query = _context.Accesorios
            .Where(a => (nombre == null || a.Nombre.Contains(nombre))
                     && (categoria == null || a.Categoria == categoria));

        var accesoriosDTO = await query
            .Select(a => new AccesorioDTO(
                a.Id,
                a.Nombre,
                a.Categoria,
                a.Compatibilidad,
                a.CantidadDisponible,
                a.Precio
            ))
            .ToListAsync();

        if (accesoriosDTO.Count == 0)
        {
            _logger.LogInformation($"{DateTime.Now} No se encontraron accesorios con los filtros especificados.");
            return NotFound("No existen accesorios disponibles con los criterios seleccionados.");
        }

        return Ok(accesoriosDTO);
    }
}
