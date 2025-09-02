using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace ODataProduct.Controllers
{
    [Route("gadget")]
    [ApiController]
    public class GadgetsController : ControllerBase
    {
        private readonly MyWorldDbContext _context;
        public GadgetsController(MyWorldDbContext context)
        {
            _context = context;
        }

        [EnableQuery]
        [HttpGet("Get")]
        public IActionResult Get()
        {
            return Ok(_context.Gadgets.AsQueryable());
        }
    }
}
