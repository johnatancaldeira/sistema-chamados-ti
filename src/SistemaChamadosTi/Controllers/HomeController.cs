using System.Diagnostics;
using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;
using SistemaChamadosTi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var chamados = await _context.Chamados
            .Include(c => c.Solicitante)
            .Include(c => c.Tecnico)
            .Include(c => c.Setor)
            .ToListAsync();

        var dashboard = DashboardService.Calcular(chamados);
        dashboard.TotalSolicitantes = await _context.Solicitantes.CountAsync();
        dashboard.TotalTecnicos = await _context.Tecnicos.CountAsync();

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
