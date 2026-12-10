using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Controllers;

public class ChamadosController : Controller
{
    private readonly AppDbContext _context;

    public ChamadosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Chamados?busca=impressora&status=Aberto&prioridade=Alta&categoria=Impressora
    public async Task<IActionResult> Index(string? busca, StatusChamado? status, PrioridadeChamado? prioridade, CategoriaChamado? categoria)
    {
        var query = _context.Chamados
            .Include(c => c.Solicitante)
            .Include(c => c.Tecnico)
            .Include(c => c.Setor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(c =>
                c.Titulo.Contains(busca) ||
                c.Descricao.Contains(busca) ||
                (c.Solicitante != null && c.Solicitante.Nome.Contains(busca)));
        }
        if (status.HasValue) query = query.Where(c => c.Status == status.Value);
        if (prioridade.HasValue) query = query.Where(c => c.Prioridade == prioridade.Value);
        if (categoria.HasValue) query = query.Where(c => c.Categoria == categoria.Value);

        ViewBag.Busca = busca;
        ViewBag.Status = status;
        ViewBag.Prioridade = prioridade;
        ViewBag.Categoria = categoria;

        return View(await query.OrderByDescending(c => c.DataAbertura).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var chamado = await _context.Chamados
            .Include(c => c.Solicitante)
            .Include(c => c.Tecnico)
            .Include(c => c.Setor)
            .Include(c => c.Comentarios)
            .FirstOrDefaultAsync(c => c.Id == id);
        return chamado == null ? NotFound() : View(chamado);
    }

    public IActionResult Create()
    {
        CarregarListas();
        return View(new Chamado { DataAbertura = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Chamado chamado)
    {
        if (ModelState.IsValid)
        {
            chamado.DataAbertura = DateTime.Now;
            chamado.DataAtualizacao = DateTime.Now;
            _context.Add(chamado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        CarregarListas(chamado);
        return View(chamado);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var chamado = await _context.Chamados.FindAsync(id);
        if (chamado == null) return NotFound();
        CarregarListas(chamado);
        return View(chamado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Chamado chamado)
    {
        if (id != chamado.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                chamado.DataAtualizacao = DateTime.Now;
                _context.Update(chamado);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Chamados.AnyAsync(c => c.Id == id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        CarregarListas(chamado);
        return View(chamado);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var chamado = await _context.Chamados
            .Include(c => c.Solicitante)
            .Include(c => c.Tecnico)
            .FirstOrDefaultAsync(c => c.Id == id);
        return chamado == null ? NotFound() : View(chamado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var chamado = await _context.Chamados.FindAsync(id);
        if (chamado != null) _context.Chamados.Remove(chamado);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void CarregarListas(Chamado? chamado = null)
    {
        ViewBag.SolicitanteId = new SelectList(_context.Solicitantes.Where(s => s.Ativo).OrderBy(s => s.Nome), "Id", "Nome", chamado?.SolicitanteId);
        ViewBag.TecnicoId = new SelectList(_context.Tecnicos.Where(t => t.Ativo).OrderBy(t => t.Nome), "Id", "Nome", chamado?.TecnicoId);
        ViewBag.SetorId = new SelectList(_context.Setores.OrderBy(s => s.Nome), "Id", "Nome", chamado?.SetorId);
    }
}
