using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Catalogo;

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
                Codigo = "IM",
                Descripcion = "Insumos y material médico para procedimientos dermatológicos."
            };
            userAccess.SetAudit(categoriaInsumos, AuditOperation.Add);

            var categoriaLimpieza = new CategoriaEntity
            {
                Nombre = CategoriaLimpieza,
                Codigo = "LB",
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
                    Ruc = "1792012345001"
                },
                new()
                {
                    RazonSocial = "Insumos Clínicos Pacífico Cía. Ltda.",
                    Direccion = "Cdla. Kennedy Norte, Av. Francisco de Orellana, Guayaquil",
                    CorreoElectronico = "pedidos@insumospacifico.ec",
                    Telefono = "04-278-9100",
                    Ruc = "0992876543001"
                },
                new()
                {
                    RazonSocial = "FAR-MED Ecuador",
                    Direccion = "Av. Amazonas N37-29, Quito",
                    CorreoElectronico = "comercial@farmed.ec",
                    Telefono = "02-290-4455",
                    Ruc = "1791567890001"
                },
                new()
                {
                    RazonSocial = "Limpieza Profesional EC",
                    Direccion = "Eloy Alfaro N52-180, Quito",
                    CorreoElectronico = "bodega@limpiezapec.ec",
                    Telefono = "02-333-7788",
                    Ruc = "1793344556001"
                },
                new()
                {
                    RazonSocial = "Suministros Hospitalarios Andes",
                    Direccion = "Calle Bolívar 10-45, Cuenca",
                    CorreoElectronico = "info@sumandes.com",
                    Telefono = "07-284-1122",
                    Ruc = "0198765432001"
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
                (CategoriaInsumos, "Jeringa 1 ml", "Jeringa estéril de 1 ml"),
                (CategoriaInsumos, "Jeringa insulina", "Jeringa calibrada para insulina"),
                (CategoriaInsumos, "Jeringa 3 cc", "Jeringa estéril de 3 cc"),
                (CategoriaInsumos, "Jeringa 5 cc", "Jeringa estéril de 5 cc"),
                (CategoriaInsumos, "Jeringa 10 cc", "Jeringa estéril de 10 cc"),
                (CategoriaInsumos, "Guante de examen", "Guantes de nitrilo desechables"),
                (CategoriaInsumos, "Bata desechable", "Bata de protección desechable"),
                (CategoriaInsumos, "Sábana azul desechable", "Sábana no tejido desechable"),
                (CategoriaInsumos, "Gorro desechable", "Gorro médico desechable"),
                (CategoriaInsumos, "Zapato desechable", "Cubrezapatos desechables"),
                (CategoriaInsumos, "Lidocaína en spray", "Anestésico tópico en spray"),
                (CategoriaInsumos, "Povidona iodada (Povidin)", "Antiséptico con povidona iodada"),
                (CategoriaInsumos, "Frasco lidocaína 2%", "Anestésico local lidocaína 2%"),
                (CategoriaInsumos, "Frasco lidocaína con epinefrina", "Anestésico con vasoconstricor"),
                (CategoriaInsumos, "Alcohol 70%", "Alcohol antiséptico 70%"),
                (CategoriaInsumos, "Hilo de nylon para sutura", "Hilo quirúrgico de nylon estéril"),
                (CategoriaInsumos, "Hoja de bisturí", "Hoja de bisturí desechable estéril"),
                (CategoriaInsumos, "Aba lenguas (depresor)", "Depresor lingual desechable"),

                (CategoriaLimpieza, "Jabón líquido", "Jabón desinfectante"),
                (CategoriaLimpieza, "Desinfectante", "Desinfectante de superficie"),
                (CategoriaLimpieza, "Cloro", "Cloro para desinfección"),
                (CategoriaLimpieza, "Amonio cuaternario", "Desinfectante de amplio espectro"),
                (CategoriaLimpieza, "Papel higiénico", "Papel higiénico institucional"),
                (CategoriaLimpieza, "Rollo de sabanilla", "Papel absorbente desechable"),
                (CategoriaLimpieza, "Toalla de papel", "Toalla desechable para secado"),
                (CategoriaLimpieza, "Tacho de basura", "Recipiente para residuos"),
                (CategoriaLimpieza, "Funda de basura", "Funda plástica para residuos")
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
