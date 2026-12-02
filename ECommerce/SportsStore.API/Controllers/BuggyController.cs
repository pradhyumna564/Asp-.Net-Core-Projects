using Microsoft.AspNetCore.Mvc;
using SportsStore.API.Errors;
using SportsStore.Infrastructure.Data;

namespace SportsStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuggyController : ControllerBase
    {
        private readonly StoreContext _context;

        public BuggyController(StoreContext context)
        {
            _context = context;
        }

        // Case A: we decide it's not found
        [HttpGet("notfound")]
        public ActionResult GetNotFound()
        {
            var thing = _context.Products.Find(999);

            if (thing == null) return NotFound(new ApiResponse(404));

            return Ok();
        }

        // Case B: real crash → caught by ExceptionMiddleware
        [HttpGet("servererror")]
        public ActionResult GetServerError()
        {
            var thing = _context.Products.Find(999);   // null
            var text = thing.ToString();               // NullReferenceException

            return Ok();
        }

        // Case A: we decide the request is bad
        [HttpGet("badrequest")]
        public ActionResult GetBadRequest()
        {
            return BadRequest(new ApiResponse(400));
        }

        // Case C: bad input → [ApiController] validation (fixed in Part 2)
        [HttpGet("badrequest/{id}")]
        public ActionResult GetValidationError(int id)
        {
            return Ok();
        }
    }
}