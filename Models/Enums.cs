using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace RestauranteApp.Models;


public enum StatusPedido
{
    [Display(Name = "Recebido")]
    Recebido = 0,

    [Display(Name = "Em Preparação")]
    EmPreparacao = 1,

    [Display(Name = "Pronto")]
    Pronto = 2,

    [Display(Name = "Em Entrega")]
    EmEntrega = 3,

    [Display(Name = "Entregue")]
    Entregue = 4,

    [Display(Name = "Cancelado")]
    Cancelado = 5
}

public enum StatusEntrega
{
    [Display(Name = "Pendente")]
    Pendente = 0,

    [Display(Name = "Saiu para Entrega")]
    SaiuParaEntrega = 1,

    [Display(Name = "Entregue")]
    Entregue = 2,

    [Display(Name = "Falha na Entrega")]
    Falha = 3
}

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        var field = enumValue.GetType().GetField(enumValue.ToString());
        var attribute = field?.GetCustomAttribute<DisplayAttribute>();
        return attribute?.Name ?? enumValue.ToString();
    }
}