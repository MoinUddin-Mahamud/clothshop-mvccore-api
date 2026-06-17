using ClothShopManagement_API.Data;
using ClothShopManagement_API.Models;
using ClothShopManagement_API.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothShopManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductCategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/productcategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCategoryViewModel>>> GetCategories()
        {
            var categories = await _context.ProductCategories
                .Select(c => new ProductCategoryViewModel
                {
                    ProductCategoryId = c.ProductCategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDescription = c.CategoryDescription
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/productcategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductCategoryViewModel>> GetCategory(int id)
        {
            var category = await _context.ProductCategories
                .Where(c => c.ProductCategoryId == id)
                .Select(c => new ProductCategoryViewModel
                {
                    ProductCategoryId = c.ProductCategoryId,
                    CategoryName = c.CategoryName,
                    CategoryDescription = c.CategoryDescription
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // POST: api/productcategories
        [HttpPost]
        public async Task<ActionResult<ProductCategoryViewModel>> PostCategory(CreateProductCategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = new ProductCategory
            {
                CategoryName = request.CategoryName,
                CategoryDescription = request.CategoryDescription
            };

            _context.ProductCategories.Add(category);
            await _context.SaveChangesAsync();

            var response = new ProductCategoryViewModel
            {
                ProductCategoryId = category.ProductCategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription
            };

            return CreatedAtAction(nameof(GetCategory), new { id = category.ProductCategoryId }, response);
        }

        // PUT: api/productcategories/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductCategoryViewModel>> PutCategory(int id, UpdateProductCategoryRequest request)
        {
            if (id != request.ProductCategoryId)
            {
                return BadRequest("ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.CategoryName = request.CategoryName;
            category.CategoryDescription = request.CategoryDescription;

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            var response = new ProductCategoryViewModel
            {
                ProductCategoryId = category.ProductCategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription
            };

            return Ok(response);
        }

        // DELETE: api/productcategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Category deleted successfully" });
        }

        private bool CategoryExists(int id)
        {
            return _context.ProductCategories.Any(e => e.ProductCategoryId == id);
        }
    }
}