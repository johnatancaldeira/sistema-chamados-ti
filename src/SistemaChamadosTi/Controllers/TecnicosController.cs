using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Controllers;

public class TecnicosController : Controller
{
    private readonly AppDbContext _context;
    public TecnicosController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Tecnicos.Include(t => t.Setor).OrderBy(t => t.Nome).ToListAsync());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var tecnico = await _context.Tecnicos.Include(t => t.Setor).FirstOrDefaultAsync(t => t.Id == id);
        return tecnico == null ? NotFound() : View(tecnico);
    }

    public IActionResult Create() { CarregarSetores(); return View(); }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tecnico tecnico)
    {
        if (!ModelState.IsValid) { CarregarSetores(tecnico); return View(tecnico); }
        _context.Add(tecnico);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var tecnico = await _context.Tecnicos.FindAsync(id);
        if (tecnico == null) return NotFound();
        CarregarSetores(tecnico);
        return View(tecnico);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tecnico tecnico)
    {
        if (id != tecnico.Id) return NotFound();
        if (!ModelState.IsValid) { CarregarSetores(tecnico); return View(tecnico); }
        _context.Update(tecnico);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var tecnico = await _context.Tecnicos.Include(t => t.Setor).FirstOrDefaultAsync(t => t.Id == id);
        return tecnico == null ? NotFound() : View(tecnico);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tecnico = await _context.Tecnicos.FindAsync(id);
        if (tecnico != null) _context.Tecnicos.Remove(tecnico);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CarregarSetores(Tecnico? tecnico = null) =>
        ViewBag.SetorId = new SelectList(_context.Setores.OrderBy(s => s.Nome), "Id", "Nome", tecnico?.SetorId);
}
