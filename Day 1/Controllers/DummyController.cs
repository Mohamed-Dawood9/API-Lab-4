using Day_1.Errors;
using Day_1.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Day_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DummyController : Controller
    {
        private readonly IStudentInterface _studentRepo;

        public DummyController(IStudentInterface StudentRepo)
        {
            _studentRepo = StudentRepo;
        }
        [HttpGet("notfound")]
        public async Task<IActionResult> GetNotFoundRequest()
        {
            var product =await _studentRepo.GetByIdAsync(1000);
            if (product == null) return NotFound(new ApiResponse(404));
            return Ok();
        }

        [HttpGet("servererror")]
        public async Task<IActionResult> GetServerError()
        {
            var product = await _studentRepo.GetByIdAsync(1000);

            var productToReturn = product.ToString(); // Exception (NullReferenceException)

            return Ok();
        }

        [HttpGet("badrequest")]
        public ActionResult GetBadRequest()
        {
            return BadRequest(new ApiResponse(400));
        }

        [HttpGet("badrequest/{id}")]
        public ActionResult GetBadRequest(int id) // Validation Error
        {
            return Ok();
        }
    }
}
