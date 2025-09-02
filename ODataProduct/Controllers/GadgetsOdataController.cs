using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace ODataProduct.Controllers
{
    public class GadgetsOdataController : ControllerBase
    {
        private readonly MyWorldDbContext _context;
        public GadgetsOdataController(MyWorldDbContext context)
        {
            _context = context;
        }

        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_context.Gadgets.AsQueryable());
        }
    }
}
