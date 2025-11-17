using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;

namespace RestauranteApp.Controllers;

public class EntregasController : Controller
{
    private readonly AppDbContext _db;
    public EntregasController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var entregas = await _db.Entregas
            .Include(e => e.Pedido).ThenInclude(p => p.Cliente)
            .OrderBy(e => e.Status).ThenByDescending(e => e.Id)
            .ToListAsync();
        return View(entregas);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ent = await _db.Entregas.Include(e => e.Pedido).ThenInclude(p => p.Cliente).FirstOrDefaultAsync(e => e.Id == id);
        if (ent == null) return NotFound();
        return View(ent);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Entrega model)
    {
        if (id != model.Id) return BadRequest();
        var ent = await _db.Entregas.FindAsync(id);
        if (ent == null) return NotFound();

        ent.EntregadorNome = model.EntregadorNome;
        ent.EntregadorTelefone = model.EntregadorTelefone;
        ent.DataSaida = model.DataSaida;
        ent.PrevisaoEntrega = model.PrevisaoEntrega;
        ent.DataEntrega = model.DataEntrega;
        ent.Status = model.Status;
        ent.Observacao = model.Observacao;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AtualizarStatus(int id, StatusEntrega status)
    {
        var ent = await _db.Entregas.FindAsync(id);
        if (ent == null) return NotFound();
        ent.Status = status;
        if (status == StatusEntrega.Entregue)
            ent.DataEntrega = DateTime.Now;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
