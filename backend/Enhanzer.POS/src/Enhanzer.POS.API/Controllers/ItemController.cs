using Enhanzer.POS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Enhanzer.POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            if (HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                return Unauthorized(new
                {
                    StatusCode = 401,
                    Message = "Please login first."
                });
            }
            var items = await _itemService.GetItemsAsync();
            return Ok(items);
        }
    }
}
