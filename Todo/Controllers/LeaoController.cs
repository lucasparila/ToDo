using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Todo.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LeaoController : ControllerBase
    {

        [HttpGet]
        public IActionResult GetLeao()
        {
            return Ok("Leão: O rei da floresta");
        }


        [HttpGet("teste")]
        public IActionResult Leao2()
        {
            return Ok();
        }
    }
}
