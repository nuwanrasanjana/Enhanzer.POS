using Enhanzer.POS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enhanzer.POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationDetailService _locationDetailService;

        public LocationController(ILocationDetailService locationDetailService)
        {
            _locationDetailService = locationDetailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetLocations()
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return Unauthorized(new
                {
                    StatusCode = 401,
                    Message = "Please login first."
                });
            }
            var locations = await _locationDetailService.GetLocationDetailsAsync();
            return Ok(locations);
        }
    }
}
