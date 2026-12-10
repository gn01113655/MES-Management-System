using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [Authorize(Policy = "Dashboard.View")]
        [HttpGet("error")]
        public IActionResult TestError()
        {
            throw new Exception("這是一個全域例外測試！");
        }
    }
}