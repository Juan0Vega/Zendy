using Ecommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(Guid userId)
        {
            var cart = await _cartService.GetCartAsync(userId);
            return Ok(cart);
        }

        [HttpPost("{userId}/add")]
        public async Task<IActionResult> AddToCart(Guid userId, [FromQuery] Guid productId, [FromQuery] int quantity)
        {
            await _cartService.AddToCartAsync(userId, productId, quantity);
            return Ok();
        }

        [HttpDelete("{userId}/remove/{productId}")]
        public async Task<IActionResult> RemoveFromCart(Guid userId, Guid productId)
        {
            await _cartService.RemoveFromCartAsync(userId, productId);
            return Ok();
        }

        [HttpGet("{userId}/total")]
        public async Task<IActionResult> GetTotal(Guid userId)
        {
            var total = await _cartService.GetTotalAsync(userId);
            return Ok(total);
        }
    }
}
