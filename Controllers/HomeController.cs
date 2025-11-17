using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;

namespace RestauranteApp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var produtos = await _db.Produtos.Where(p => p.Ativo).OrderBy(p => p.Categoria).ThenBy(p => p.Nome).ToListAsync();
        return View(produtos);
    }
}
