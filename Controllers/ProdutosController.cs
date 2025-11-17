using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;

namespace RestauranteApp.Controllers;

public class ProdutosController : Controller
{
    private readonly AppDbContext _db;
    public ProdutosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() => View(await _db.Produtos.ToListAsync());

    public IActionResult Create() => View(new Produto());

    [HttpPost]
    public async Task<IActionResult> Create(Produto model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Produtos.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Produto model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        _db.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _db.Produtos.FindAsync(id);
        if (p == null) return NotFound();
        _db.Produtos.Remove(p);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
