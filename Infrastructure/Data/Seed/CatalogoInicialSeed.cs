using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Entities.Productos;

namespace Infrastructure.Data.Seed
{
    public static class CatalogoInicialSeed
    {
        private const string CategoriaInsumos = "Insumos médicos";
        private const string CategoriaLimpieza = "Limpieza y bodega";

        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            await SeedCategoriasSiVacioAsync(context, userAccess);
            await SeedProveedoresSiVacioAsync(context, userAccess);
            await SeedProductosSiVacioAsync(context, userAccess);
        }

        private static async Task SeedCategoriasSiVacioAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            if (await context.Categorias.AnyAsync())
                return;

            var categoriaInsumos = new CategoriaEntity
            {
                Nombre = CategoriaInsumos,
                Descripcion = "Insumos y material médico para procedimientos dermatológicos."
            };
            userAccess.SetAudit(categoriaInsumos, AuditOperation.Add);

            var categoriaLimpieza = new CategoriaEntity
            {
                Nombre = CategoriaLimpieza,
                Descripcion = "Productos de aseo, desinfección y consumibles de bodega."
            };
            userAccess.SetAudit(categoriaLimpieza, AuditOperation.Add);

            await context.Categorias.AddRangeAsync(categoriaInsumos, categoriaLimpieza);
            await context.SaveChangesAsync();
        }

        private static async Task SeedProveedoresSiVacioAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            if (await context.Proveedores.AnyAsync())
                return;

            var proveedores = new ProveedorEntity[]
            {
                new()
                {
                    RazonSocial = "Distribuidora Médica del Norte S.A.",
                    Direccion = "Av. 6 de Diciembre N32-123 y Colón, Quito",
                    CorreoElectronico = "ventas@dmednorte.com.ec",
                    Telefono = "02-234-5600",
                    PersonaResponsable = "Ing. María Fernanda López",
                    Ruc = "1792012345001",
                    Observaciones = "Insumos médicos y descartables."
                },
                new()
                {
                    RazonSocial = "Insumos Clínicos Pacífico Cía. Ltda.",
                    Direccion = "Cdla. Kennedy Norte, Av. Francisco de Orellana, Guayaquil",
                    CorreoElectronico = "pedidos@insumospacifico.ec",
                    Telefono = "04-278-9100",
                    PersonaResponsable = "Carlos Mendoza",
                    Ruc = "0992876543001",
                    Observaciones = "Jeringas, guantes y material de curación."
                },
                new()
                {
                    RazonSocial = "FAR-MED Ecuador",
                    Direccion = "Av. Amazonas N37-29, Quito",
                    CorreoElectronico = "comercial@farmed.ec",
                    Telefono = "02-290-4455",
                    PersonaResponsable = "Dra. Ana Rivadeneira",
                    Ruc = "1791567890001",
                    Observaciones = "Medicamentos tópicos y anestésicos locales."
                },
                new()
                {
                    RazonSocial = "Limpieza Profesional EC",
                    Direccion = "Eloy Alfaro N52-180, Quito",
                    CorreoElectronico = "bodega@limpiezapec.ec",
                    Telefono = "02-333-7788",
                    PersonaResponsable = "Roberto Salas",
                    Ruc = "1793344556001",
                    Observaciones = "Químicos, papel y artículos de aseo institucional."
                },
                new()
                {
                    RazonSocial = "Suministros Hospitalarios Andes",
                    Direccion = "Calle Bolívar 10-45, Cuenca",
                    CorreoElectronico = "info@sumandes.com",
                    Telefono = "07-284-1122",
                    PersonaResponsable = "Paula Jaramillo",
                    Ruc = "0198765432001",
                    Observaciones = "Bisturí, hilos y material quirúrgico menor."
                }
            };

            foreach (var p in proveedores)
            {
                userAccess.SetAudit(p, AuditOperation.Add);
                await context.Proveedores.AddAsync(p);
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedProductosSiVacioAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            if (await context.Productos.AnyAsync())
                return;

            var categorias = await context.Categorias
                .AsNoTracking()
                .Where(t => t.Nombre == CategoriaInsumos || t.Nombre == CategoriaLimpieza)
                .ToListAsync();

            if (categorias.Count == 0)
                return;

            var idPorCategoriaNombre = categorias.ToDictionary(t => t.Nombre, t => t.Id);

            var filas = new (string CategoriaNombre, string Producto, string? Desc)[]
            {
                (CategoriaInsumos, "Jeringa 1 ml", null),
                (CategoriaInsumos, "Jeringa insulina", null),
                (CategoriaInsumos, "Jeringa 3 cc", null),
                (CategoriaInsumos, "Jeringa 5 cc", null),
                (CategoriaInsumos, "Jeringa 10 cc", null),
                (CategoriaInsumos, "Guante de examen", null),
                (CategoriaInsumos, "Bata desechable", null),
                (CategoriaInsumos, "Sábana azul desechable", null),
                (CategoriaInsumos, "Gorro desechable", null),
                (CategoriaInsumos, "Zapato desechable", null),
                (CategoriaInsumos, "Lidocaína en spray", null),
                (CategoriaInsumos, "Povidona iodada (Povidin)", null),
                (CategoriaInsumos, "Frasco lidocaína 2%", null),
                (CategoriaInsumos, "Frasco lidocaína con epinefrina", null),
                (CategoriaInsumos, "Alcohol 70%", null),
                (CategoriaInsumos, "Hilo de nylon para sutura", null),
                (CategoriaInsumos, "Hoja de bisturí", null),
                (CategoriaInsumos, "Aba lenguas (depresor)", null),

                (CategoriaLimpieza, "Jabón líquido", null),
                (CategoriaLimpieza, "Desinfectante", null),
                (CategoriaLimpieza, "Cloro", null),
                (CategoriaLimpieza, "Amonio cuaternario", null),
                (CategoriaLimpieza, "Papel higiénico", null),
                (CategoriaLimpieza, "Rollo de sabanilla", null),
                (CategoriaLimpieza, "Toalla de papel", null),
                (CategoriaLimpieza, "Tacho de basura", null),
                (CategoriaLimpieza, "Funda de basura", null)
            };

            foreach (var (categoriaNombre, producto, desc) in filas)
            {
                if (!idPorCategoriaNombre.TryGetValue(categoriaNombre, out var categoriaId))
                    continue;

                var entity = new ProductoEntity
                {
                    CategoriaId = categoriaId,
                    Nombre = producto,
                    Descripcion = desc
                };
                userAccess.SetAudit(entity, AuditOperation.Add);
                await context.Productos.AddAsync(entity);
            }

            await context.SaveChangesAsync();
        }
    }
}
