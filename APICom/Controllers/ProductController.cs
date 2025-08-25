using APICom.DataAccessLayer;
using APICom.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace APICom.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ajouter un produit
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            if (product == null) return BadRequest("Product is null");
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        // Récupérer tous les produits
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }
        // Méthode pour mettre à jour un produit (PUT)
        [HttpPut("{id}")]  // Ne pas inclure 'api/Product/' ici
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            _context.Entry(product).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            // Find the product by ID
            var product = await _context.Products.FindAsync(id);

            // If the product doesn't exist, return a NotFound response with a custom message
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            // Remove the product from the context
            _context.Products.Remove(product);

            // Save changes to the database
            await _context.SaveChangesAsync();

            // Return NoContent (204) to indicate successful deletion with no content
            return NoContent();
        }


    }

}
