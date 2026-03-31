using Microsoft.AspNetCore.Mvc;

namespace HermanProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public ActionResult<string> Get()
        {
            return "你好";
        }
    }
}
