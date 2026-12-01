using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sigca.Data;
using Sigca.Models;

namespace Sigca.Controllers;

// HU-02 (Jimmy): profesionales, especialidades y bloques; rechazar traslapes.
[Authorize(Roles = Roles.Coordinacion)]
public class DisponibilidadController : Controller
{
    private readonly AppDbContext _db;

    public DisponibilidadController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await CargarIndexAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearProfesional(ProfesionalFormModel model)
    {
        if (!await _db.Especialidades.AnyAsync(e => e.Id == model.EspecialidadId))
            ModelState.AddModelError(nameof(model.EspecialidadId), "La especialidad seleccionada no existe.");

        if (!ModelState.IsValid) return await VolverAlIndexAsync();

        _db.Profesionales.Add(new Profesional
        {
            Nombre = model.Nombre.Trim(),
            EspecialidadId = model.EspecialidadId
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarProfesional(int id, ProfesionalFormModel model)
    {
        var profesional = await _db.Profesionales.FindAsync(id);
        if (profesional == null) return NotFound();

        if (!await _db.Especialidades.AnyAsync(e => e.Id == model.EspecialidadId))
            ModelState.AddModelError(nameof(model.EspecialidadId), "La especialidad seleccionada no existe.");

        if (!ModelState.IsValid) return await VolverAlIndexAsync();

        profesional.Nombre = model.Nombre.Trim();
        profesional.EspecialidadId = model.EspecialidadId;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarProfesional(int id)
    {
        var profesional = await _db.Profesionales
            .Include(p => p.Bloques)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (profesional == null) return NotFound();

        if (await _db.Citas.AnyAsync(c => c.ProfesionalId == id))
        {
            ModelState.AddModelError("", "No se puede eliminar un profesional con citas registradas.");
            return await VolverAlIndexAsync();
        }

        _db.Bloques.RemoveRange(profesional.Bloques);
        _db.Profesionales.Remove(profesional);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearBloque(BloqueDisponibilidadFormModel model)
    {
        if (!await ValidarBloqueAsync(model, null)) return await VolverAlIndexAsync();

        _db.Bloques.Add(new BloqueDisponibilidad
        {
            ProfesionalId = model.ProfesionalId,
            Dia = model.Dia,
            HoraInicio = model.HoraInicio!.Value,
            HoraFin = model.HoraFin!.Value
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarBloque(int id, BloqueDisponibilidadFormModel model)
    {
        var bloque = await _db.Bloques.FindAsync(id);
        if (bloque == null) return NotFound();
        if (!await ValidarBloqueAsync(model, id)) return await VolverAlIndexAsync();

        bloque.ProfesionalId = model.ProfesionalId;
        bloque.Dia = model.Dia;
        bloque.HoraInicio = model.HoraInicio!.Value;
        bloque.HoraFin = model.HoraFin!.Value;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarBloque(int id)
    {
        var bloque = await _db.Bloques.FindAsync(id);
        if (bloque == null) return NotFound();

        _db.Bloques.Remove(bloque);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> ValidarBloqueAsync(BloqueDisponibilidadFormModel model, int? idExcluir)
    {
        if (!ModelState.IsValid) return false;

        if (!await _db.Profesionales.AnyAsync(p => p.Id == model.ProfesionalId))
        {
            ModelState.AddModelError(nameof(model.ProfesionalId), "El profesional seleccionado no existe.");
            return false;
        }

        if (!BloqueDisponibilidadRules.EsRangoValido(model.HoraInicio!.Value, model.HoraFin!.Value))
        {
            ModelState.AddModelError(nameof(model.HoraInicio), "La hora de inicio debe ser anterior a la hora de fin.");
            return false;
        }

        var existentes = await _db.Bloques
            .Where(b => b.ProfesionalId == model.ProfesionalId && b.Dia == model.Dia)
            .ToListAsync();
        if (BloqueDisponibilidadRules.HayTraslape(
            existentes, model.ProfesionalId, model.Dia, model.HoraInicio.Value, model.HoraFin.Value, idExcluir))
        {
            ModelState.AddModelError(nameof(model.HoraInicio), "El bloque se traslapa con otra disponibilidad.");
            return false;
        }

        return true;
    }

    private async Task<IActionResult> VolverAlIndexAsync() =>
        View(nameof(Index), await CargarIndexAsync());

    private async Task<DisponibilidadIndexViewModel> CargarIndexAsync() =>
        new()
        {
            Profesionales = await _db.Profesionales
                .Include(p => p.Especialidad)
                .Include(p => p.Bloques)
                .OrderBy(p => p.Nombre)
                .ToListAsync(),
            Especialidades = await _db.Especialidades.OrderBy(e => e.Nombre).ToListAsync()
        };
}
