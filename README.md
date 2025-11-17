# RestauranteApp (ASP.NET Core MVC + EF Core)

## Rodar localmente (SQL Server LocalDB)
1. Instale o SDK .NET 8.
2. Na pasta do projeto, instale os pacotes (já referenciados no csproj).
3. Execute as migrações:
   ```bash
   dotnet tool restore
   dotnet ef migrations add Initial
   dotnet ef database update
   ```
4. Rode a aplicação:
   ```bash
   dotnet run
   ```

A base será criada com dados seed (1 cliente demo, alguns produtos).

## O que há
- **Cardápio** (Home) exibindo produtos ativos.
- **Admin Produtos** CRUD.
- **Pedidos**: criar pedido (seleciona cliente e itens), calcula total, gera entrega pendente automaticamente; detalhar pedido e alterar status.
- **Entregas**: listar e editar informações/status da entrega.

Ajuste a connection string em `appsettings.json` se necessário.
