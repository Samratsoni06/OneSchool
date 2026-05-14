using OneSchool.AppDbContext;

namespace OneSchool.Repository.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IDbContext _context;
        public AdminService(IDbContext context)
        {
            _context = context;
        }

    }
}
