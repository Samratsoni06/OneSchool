using OneSchool.AppDbContext;

namespace OneSchool.Repository.Use
{
    public class UserService : IUserService
    {
        private readonly IDbContext _context;
        public UserService(IDbContext context)
        {
            _context = context;
        }
    }
}
