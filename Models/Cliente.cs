using System.ComponentModel.DataAnnotations;

namespace RestauranteApp.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = "";

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    [Phone, StringLength(20)]
    public string? Telefone { get; set; }

    [StringLength(200)]
    public string? Endereco { get; set; }

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
