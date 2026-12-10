using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Controllers;

public class SolicitantesController : Controller
{
    private readonly AppDbContext _context;
    public SolicitantesController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Solicitantes.Include(s => s.Setor).OrderBy(s => s.Nome).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var solicitante = await _context.Solicitantes.Include(s => s.Setor).FirstOrDefaultAsync(s => s.Id == id);
        return solicitante == null ? NotFound() : View(solicitante);
    }

    public IActionResult Create() { CarregarSetores(); return View(); }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Solicitante solicitante)
    {
        if (!ModelState.IsValid) { CarregarSetores(solicitante); return View(solicitante); }
        _context.Add(solicitante);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var solicitante = await _context.Solicitantes.FindAsync(id);
        if (solicitante == null) return NotFound();
        CarregarSetores(solicitante);
        return View(solicitante);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Solicitante solicitante)
    {
        if (id != solicitante.Id) return NotFound();
        if (!ModelState.IsValid) { CarregarSetores(solicitante); return View(solicitante); }
        _context.Update(solicitante);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var solicitante = await _context.Solicitantes.Include(s => s.Setor).FirstOrDefaultAsync(s => s.Id == id);
        return solicitante == null ? NotFound() : View(solicitante);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var solicitante = await _context.Solicitantes.FindAsync(id);
        if (solicitante != null) _context.Solicitantes.Remove(solicitante);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CarregarSetores(Solicitante? solicitante = null) =>
        ViewBag.SetorId = new SelectList(_context.Setores.OrderBy(s => s.Nome), "Id", "Nome", solicitante?.SetorId);
}
