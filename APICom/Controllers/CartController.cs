using APICom.Model;
using APICom.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace APICom.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepository;

        public CartController(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        [HttpGet]
        [Route("GetCart")]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.Identity.Name; // Obtenir l'identifiant de l'utilisateur
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            return Ok(cart);
        }

        [HttpPost]
        [Route("AddToCart")]
        public async Task<IActionResult> AddToCart([FromBody] Product product)
        {
            var userId = User.Identity.Name;
            await _cartRepository.AddToCartAsync(userId, product);
            return Ok("Produit ajouté au panier");
        }

        [HttpDelete]
        [Route("RemoveFromCart/{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = User.Identity.Name;
            await _cartRepository.RemoveFromCartAsync(userId, productId);
            return Ok("Produit retiré du panier");
        }

        [HttpDelete]
        [Route("ClearCart")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.Identity.Name;
            await _cartRepository.ClearCartAsync(userId);
            return Ok("Panier vidé");
        }
    }
}
