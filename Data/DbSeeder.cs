using InventoryManagementAPI.Models;

namespace InventoryManagementAPI.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext dbContext)
        {
            if (!dbContext.Productos.Any())
            {
                dbContext.Productos.AddRange(
                    new Producto { Nombre = "Balon Spalding", Categoria = "Baloncesto", Precio = 39.99m, Stock = 25, StockMinimo = 5 },
                    new Producto { Nombre = "Camiseta Visitante", Categoria = "Ropa", Precio = 24.99m, Stock = 40, StockMinimo = 10 },
                    new Producto { Nombre = "Tenis Pro Court", Categoria = "Calzado", Precio = 89.99m, Stock = 18, StockMinimo = 4 },
                    new Producto { Nombre = "Muñequera Pack", Categoria = "Accesorios", Precio = 12.50m, Stock = 30, StockMinimo = 8 }
                );

                await dbContext.SaveChangesAsync();
            }

            if (!dbContext.Clientes.Any())
            {
                dbContext.Clientes.AddRange(
                    new Cliente { Nombre = "Carlos Pena", Telefono = "809-555-0101", Correo = "carlos.pena@example.com" },
                    new Cliente { Nombre = "Ana Torres", Telefono = "809-555-0102", Correo = "ana.torres@example.com" },
                    new Cliente { Nombre = "Luis Romero", Telefono = "809-555-0103", Correo = "luis.romero@example.com" },
                    new Cliente { Nombre = "Marta Diaz", Telefono = "809-555-0104", Correo = "marta.diaz@example.com" }
                );

                await dbContext.SaveChangesAsync();
            }

            if (!dbContext.Empleados.Any())
            {
                dbContext.Empleados.AddRange(
                    new Empleado { Nombre = "Jose Alvarez", Usuario = "jalvarez", Password = "Pass123!", Rol = "Administrador" },
                    new Empleado { Nombre = "Laura Gomez", Usuario = "lgomez", Password = "Pass123!", Rol = "Ventas" },
                    new Empleado { Nombre = "Pedro Castillo", Usuario = "pcastillo", Password = "Pass123!", Rol = "Inventario" },
                    new Empleado { Nombre = "Sofia Ramos", Usuario = "sramos", Password = "Pass123!", Rol = "Cajera" }
                );

                await dbContext.SaveChangesAsync();
            }

            if (!dbContext.MovimientosInventario.Any())
            {
                var productos = dbContext.Productos.OrderBy(p => p.Id).Take(4).ToList();

                if (productos.Count >= 4)
                {
                    dbContext.MovimientosInventario.AddRange(
                        new MovimientoInventario { ProductoId = productos[0].Id, TipoMovimiento = "Entrada", Cantidad = 15, Fecha = DateTime.UtcNow.AddDays(-4) },
                        new MovimientoInventario { ProductoId = productos[1].Id, TipoMovimiento = "Salida", Cantidad = 3, Fecha = DateTime.UtcNow.AddDays(-3) },
                        new MovimientoInventario { ProductoId = productos[2].Id, TipoMovimiento = "Entrada", Cantidad = 8, Fecha = DateTime.UtcNow.AddDays(-2) },
                        new MovimientoInventario { ProductoId = productos[3].Id, TipoMovimiento = "Salida", Cantidad = 2, Fecha = DateTime.UtcNow.AddDays(-1) }
                    );

                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
