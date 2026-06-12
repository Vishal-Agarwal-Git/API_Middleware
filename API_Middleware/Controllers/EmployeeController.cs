using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Middleware.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var employee = new
            {
                FirstName = "Vishal",
                LastName = "Agarwal"
            };
            return Ok(employee);
        }
    }
}
