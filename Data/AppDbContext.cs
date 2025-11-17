using Microsoft.EntityFrameworkCore;
using RestauranteApp.Models;

namespace RestauranteApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();
    public DbSet<Entrega> Entregas => Set<Entrega>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PedidoItem>()
            .HasOne(i => i.Pedido)
            .WithMany(p => p.Itens)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PedidoItem>()
            .HasOne(i => i.Produto)
            .WithMany(p => p.PedidoItens)
            .HasForeignKey(i => i.ProdutoId);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Entrega)
            .WithOne(e => e.Pedido!)
            .HasForeignKey<Entrega>(e => e.PedidoId);

        // Decimal precision
        modelBuilder.Entity<Produto>().Property(p => p.Preco).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Pedido>().Property(p => p.Total).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<PedidoItem>().Property(p => p.PrecoUnitario).HasColumnType("decimal(18,2)");
    }
}

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Produtos.Any())
        {
            db.Produtos.AddRange(
                new Produto { Nome = "Hambúrguer Clássico", Descricao = "Pão, carne, queijo, alface e tomate", Preco = 22.90m, Categoria = "Lanches" },
                new Produto { Nome = "Batata Frita", Descricao = "Porção pequena", Preco = 9.90m, Categoria = "Acompanhamentos" },
                new Produto { Nome = "Refrigerante Lata", Descricao = "350ml", Preco = 6.50m, Categoria = "Bebidas" },
                new Produto { Nome = "Pizza Mussarela", Descricao = "8 fatias", Preco = 39.90m, Categoria = "Pizzas" }
            );
        }

        if (!db.Clientes.Any())
        {
            db.Clientes.AddRange(
                new Cliente { Nome = "Cliente Demo", Email = "cliente@demo.com", Telefone = "11999999999", Endereco = "Rua Exemplo, 123" }
            );
        }

        db.SaveChanges();
    }
}
