using SistemaChamadosTi.Data;
using SistemaChamadosTi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosTi.Controllers;

public class ComentariosController : Controller
{
    private readonly AppDbContext _context;
    public ComentariosController(AppDbContext context) => _context = context;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Comentario comentario)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Details", "Chamados", new { id = comentario.ChamadoId });
        }
        comentario.Data = DateTime.Now;
        _context.Add(comentario);
        var chamado = await _context.Chamados.FindAsync(comentario.ChamadoId);
        if (chamado != null) chamado.DataAtualizacao = DateTime.Now;
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", "Chamados", new { id = comentario.ChamadoId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var comentario = await _context.Comentarios
            .Include(c => c.Chamado)
            .FirstOrDefaultAsync(c => c.Id == id);
        return comentario == null ? NotFound() : View(comentario);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var comentario = await _context.Comentarios.FindAsync(id);
        var chamadoId = comentario?.ChamadoId;
        if (comentario != null) _context.Comentarios.Remove(comentario);
        await _context.SaveChangesAsync();
        return chamadoId.HasValue
            ? RedirectToAction("Details", "Chamados", new { id = chamadoId.Value })
            : RedirectToAction("Index", "Chamados");
    }
}
