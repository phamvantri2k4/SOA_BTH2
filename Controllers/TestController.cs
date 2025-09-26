using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("Đây là API Public, ai cũng gọi được!");

        [Authorize]
        [HttpGet("private")]
        public IActionResult Private() => Ok("Đây là API Private, cần JWT token!");
    }
}
