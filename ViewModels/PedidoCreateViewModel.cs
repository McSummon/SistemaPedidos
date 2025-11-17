using Microsoft.AspNetCore.Mvc.Rendering;
using RestauranteApp.Models;

namespace RestauranteApp.ViewModels;

public class PedidoCreateViewModel
{
    public SelectList? Clientes { get; set; }
    public List<Produto> Produtos { get; set; } = new();
}

public class PedidoCreateInput
{
    public int ClienteId { get; set; }
    public List<PedidoCreateItem> Itens { get; set; } = new();
}

public class PedidoCreateItem
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
