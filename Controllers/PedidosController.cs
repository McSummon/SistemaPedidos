using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Data;
using RestauranteApp.Models;
using RestauranteApp.ViewModels;

namespace RestauranteApp.Controllers;

public class PedidosController : Controller
{
    private readonly AppDbContext _db;
    public PedidosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var pedidos = await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.Id)
            .ToListAsync();
        return View(pedidos);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new PedidoCreateViewModel
        {
            Clientes = new SelectList(await _db.Clientes.ToListAsync(), "Id", "Nome"),
            Produtos = await _db.Produtos.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PedidoCreateInput input)
    {
        if (input.ClienteId <= 0 || input.Itens is null || input.Itens.Count == 0)
        {
            ModelState.AddModelError("", "Selecione um cliente e ao menos um item.");
        }

        // validate quantities
        if (input.Itens != null && input.Itens.Any(i => i.Quantidade <= 0))
            ModelState.AddModelError("", "Quantidade inválida em um ou mais itens.");

        if (!ModelState.IsValid)
        {
            var vm = new PedidoCreateViewModel
            {
                Clientes = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await _db.Clientes.ToListAsync(), "Id", "Nome"),
                Produtos = await _db.Produtos.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync()
            };
            return View(vm);
        }

        var produtos = await _db.Produtos.Where(p => input.Itens!.Select(i => i.ProdutoId).Contains(p.Id)).ToListAsync();

        var pedido = new Pedido
        {
            ClienteId = input.ClienteId,
            DataCriacao = DateTime.Now,
            Status = StatusPedido.Recebido,
        };

        decimal total = 0m;
        foreach (var i in input.Itens!)
        {
            var prod = produtos.First(p => p.Id == i.ProdutoId);
            var pi = new PedidoItem
            {
                ProdutoId = prod.Id,
                Quantidade = i.Quantidade,
                PrecoUnitario = prod.Preco
            };
            total += pi.Quantidade * pi.PrecoUnitario;
            pedido.Itens.Add(pi);
        }
        pedido.Total = total;

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        // cria entrega pendente
        _db.Entregas.Add(new Entrega
        {
            PedidoId = pedido.Id,
            Status = StatusEntrega.Pendente,
            PrevisaoEntrega = DateTime.Now.AddMinutes(40)
        });
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = pedido.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .Include(p => p.Entrega)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pedido == null) return NotFound();
        return View(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> AtualizarStatus(int id, StatusPedido status)
    {
        var pedido = await _db.Pedidos.FindAsync(id);
        if (pedido == null) return NotFound();
        pedido.Status = status;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
}
