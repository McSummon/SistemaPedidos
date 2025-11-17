using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteApp.Models;

public class Pedido
{
    public int Id { get; set; }

    [Required]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public StatusPedido Status { get; set; } = StatusPedido.Recebido;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public ICollection<PedidoItem> Itens { get; set; } = new List<PedidoItem>();

    public Entrega? Entrega { get; set; }
}
