using Infrastructure.Data.Enums;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Entities.Catalogo;

namespace Infrastructure.Data.Seed
{
    public static class ProductoFichasSeed
    {
        private const string CategoriaInsumos = "Insumos médicos";

        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            await SeedProductoFichasSiVacioAsync(context, userAccess);
        }

        private static async Task SeedProductoFichasSiVacioAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            if (await context.ProductoFichas.AnyAsync())
                return;

            var categoria = await context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Nombre == CategoriaInsumos);
            
            if (categoria == null)
                return;

            var productos = await context.Productos
                .AsNoTracking()
                .Where(p => p.CategoriaId == categoria.Id)
                .Take(4)
                .ToListAsync();

            var proveedores = await context.Proveedores
                .AsNoTracking()
                .Take(3)
                .ToListAsync();

            if (productos.Count < 4 || proveedores.Count < 3)
                return;

            var anna = DateTime.Now.Year.ToString().Substring(2);
            var user = userAccess.GetCurrentUser();

            // Ficha 1
            await CreateProductoFicha(context, userAccess, categoria, productos[0], proveedores[0], 
                $"{categoria.Codigo}{anna}000001", 150.50m, 100, "LOTE-001-2026", user);

            // Ficha 2
            await CreateProductoFicha(context, userAccess, categoria, productos[1], proveedores[1], 
                $"{categoria.Codigo}{anna}000002", 85.75m, 250, "LOTE-002-2026", user);

            // Ficha 3
            await CreateProductoFicha(context, userAccess, categoria, productos[2], proveedores[2], 
                $"{categoria.Codigo}{anna}000003", 320.00m, 50, "LOTE-003-2026", user);

            // Ficha 4
            await CreateProductoFicha(context, userAccess, categoria, productos[3], proveedores[0], 
                $"{categoria.Codigo}{anna}000004", 45.25m, 500, "LOTE-004-2026", user);

            await context.SaveChangesAsync();
        }

        private static async Task CreateProductoFicha(ApplicationDbContext context, IUserAccessOperations userAccess, 
            CategoriaEntity categoria, 
            ProductoEntity producto, 
            ProveedorEntity proveedor,
            string codigo, decimal costo, int cantidad, string numeroLote, (long Id, string Names, string Identification, IEnumerable<string> Roles) user)
        {
            var ficha = new ProductoFichaEntity
            {
                Codigo = codigo,
                ProductoId = producto.Id,
                ProveedorId = proveedor.Id,
                CostoUnitario = costo,
                CantidadTotal = cantidad,
                Observaciones = $"Ficha de demostración - {producto.Nombre}",
                Lotes = new List<ProductoFichaLoteEntity>()
            };
            userAccess.SetAudit(ficha, AuditOperation.Add);

            var lote = new ProductoFichaLoteEntity
            {
                NumeroLote = numeroLote,
                CantidadInicial = cantidad,
                CantidadActual = cantidad,
                FechaVencimiento = DateTime.Now.AddDays(180),
                CostoUnitario = costo,
                Observaciones = $"Lote inicial para {producto.Nombre}",
                ProductoFicha = ficha
            };
            userAccess.SetAudit(lote, AuditOperation.Add);

            var tracking = new ProductoFichaTrackingEntity
            {
                Operacion = ProductoFichaTrackingOperationEnum.INGRESO,
                Cantidad = cantidad,
                CantidadAnterior = 0,
                CantidadNueva = cantidad,
                FechaOperacion = DateTime.Now,
                UsuarioNombre = user.Names,
                Notas = "Ingreso inicial de demostración",
                ProductoFicha = ficha,
                ProductoFichaLote = lote
            };
            userAccess.SetAudit(tracking, AuditOperation.Add);

            lote.Trackings.Add(tracking);
            ficha.Lotes.Add(lote);

            await context.ProductoFichas.AddAsync(ficha);
        }
    }
}
