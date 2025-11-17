using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models;

public class Produto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = "";

    [StringLength(300)]
    public string? Descricao { get; set; }

    [Range(0, 100000)]
    public decimal Preco { get; set; }

    [StringLength(100)]
    public string? Categoria { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<PedidoItem> PedidoItens { get; set; } = new List<PedidoItem>();
}
