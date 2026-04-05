using Infrastructure.Data.Context;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Interfaces.Identity;

namespace Infrastructure.Data.Seed
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserAccessOperations _userAccess;
        private readonly IUserRepository _userRepository;
        private readonly ICryptoService _crypto;

        public DatabaseSeeder(
            ApplicationDbContext context,
            IUserAccessOperations userAccess,
            IUserRepository userRepository,
            ICryptoService crypto)
        {
            _context = context;
            _userAccess = userAccess;
            _userRepository = userRepository;
            _crypto = crypto;
        }

        public async Task SeedAsync()
        {
            await IdentityRolesSeed.SeedAsync(_context, _userAccess);
            await IdentityModulesPermissionsSeed.SeedAsync(_context, _userAccess);
            await IdentityAdminRolePermissionsSeed.SeedAsync(_context, _userAccess);
            await IdentityDefaultUserSeed.SeedAsync(_context, _userAccess, _userRepository, _crypto);
            await CatalogoInicialSeed.SeedAsync(_context, _userAccess);
            await ProductoFichasSeed.SeedAsync(_context, _userAccess);
        }
    }
}
