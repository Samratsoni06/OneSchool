using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OneSchool.Models.User;
using OneSchool.Repository.Use;

namespace OneSchool.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ILogger<UserController> _logger;
        private readonly IConfiguration _config;
        private readonly IUserService _user;

        public UserController(IHttpContextAccessor contextAccessor, ILogger<UserController> logger, IConfiguration config, IUserService user)
        {
            _contextAccessor = contextAccessor;
            _logger = logger;
            _config = config;
            _user = user;
        }

        [AllowAnonymous]
        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin user)
        {
            return RedirectToAction("Index");
        }
    }
}
