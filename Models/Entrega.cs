using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models;

public class Entrega
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    [StringLength(100)]
    public string? EntregadorNome { get; set; }

    [StringLength(20)]
    public string? EntregadorTelefone { get; set; }

    public DateTime? DataSaida { get; set; }
    public DateTime? PrevisaoEntrega { get; set; }
    public DateTime? DataEntrega { get; set; }

    public StatusEntrega Status { get; set; } = StatusEntrega.Pendente;

    [StringLength(200)]
    public string? Observacao { get; set; }
}
