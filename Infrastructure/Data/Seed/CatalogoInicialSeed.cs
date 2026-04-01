using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Entities.Catalogo;
using Infrastructure.Data.Entities.Productos;
using Infrastructure.Data.Entities.Proveedor;

namespace Infrastructure.Data.Seed
{
    public static class CatalogoInicialSeed
    {
        private const string TipoInsumos = "Insumos médicos";
        private const string TipoLimpieza = "Limpieza y bodega";

        public static async Task SeedAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            await SeedTiposSiVacioAsync(context, userAccess);
            await SeedProveedoresSiVacioAsync(context, userAccess);
            await SeedProductosSiVacioAsync(context, userAccess);
        }

        private static async Task SeedTiposSiVacioAsync(ApplicationDbContext context, IUserAccessOperations userAccess)
        {
            if (await context.Tipos.AnyAsync())
                return;

            var tipoInsumos = new TipoEntity
            {
                Nombre = TipoInsumos,
                Descripcion = "Insumos y material médico para procedimientos dermatológicos."
            };
            userAccess.SetAudit(tipoInsumos, AuditOperation.Add);

            var tipoLimpieza = new TipoEntity
            {
                Nombre = TipoLimpieza,
                Descripcion = "Productos de aseo, desinfección y consumibles de bodega."
            };
            userAccess.SetAudit(tipoLimpieza, AuditOperation.Add);

            await context.Tipos.AddRangeAsync(tipoInsumos, tipoLimpieza);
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

            var tipos = await context.Tipos
                .AsNoTracking()
                .Where(t => t.Nombre == TipoInsumos || t.Nombre == TipoLimpieza)
                .ToListAsync();

            if (tipos.Count == 0)
                return;

            var idPorTipoNombre = tipos.ToDictionary(t => t.Nombre, t => t.Id);

            var filas = new (string TipoNombre, string Producto, string? Desc)[]
            {
                (TipoInsumos, "Jeringa 1 ml", null),
                (TipoInsumos, "Jeringa insulina", null),
                (TipoInsumos, "Jeringa 3 cc", null),
                (TipoInsumos, "Jeringa 5 cc", null),
                (TipoInsumos, "Jeringa 10 cc", null),
                (TipoInsumos, "Guante de examen", null),
                (TipoInsumos, "Bata desechable", null),
                (TipoInsumos, "Sábana azul desechable", null),
                (TipoInsumos, "Gorro desechable", null),
                (TipoInsumos, "Zapato desechable", null),
                (TipoInsumos, "Lidocaína en spray", null),
                (TipoInsumos, "Povidona iodada (Povidin)", null),
                (TipoInsumos, "Frasco lidocaína 2%", null),
                (TipoInsumos, "Frasco lidocaína con epinefrina", null),
                (TipoInsumos, "Alcohol 70%", null),
                (TipoInsumos, "Hilo de nylon para sutura", null),
                (TipoInsumos, "Hoja de bisturí", null),
                (TipoInsumos, "Aba lenguas (depresor)", null),

                (TipoLimpieza, "Jabón líquido", null),
                (TipoLimpieza, "Desinfectante", null),
                (TipoLimpieza, "Cloro", null),
                (TipoLimpieza, "Amonio cuaternario", null),
                (TipoLimpieza, "Papel higiénico", null),
                (TipoLimpieza, "Rollo de sabanilla", null),
                (TipoLimpieza, "Toalla de papel", null),
                (TipoLimpieza, "Tacho de basura", null),
                (TipoLimpieza, "Funda de basura", null)
            };

            foreach (var (tipoNombre, producto, desc) in filas)
            {
                if (!idPorTipoNombre.TryGetValue(tipoNombre, out var tipoId))
                    continue;

                var entity = new ProductoEntity
                {
                    TipoId = tipoId,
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
