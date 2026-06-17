using ClothShopManagement_API.Data;
using ClothShopManagement_API.DTO;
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
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.ProductCategory)
                .Select(p => new ProductViewModel
                {
                    ProductId          = p.ProductId,
                    ProductName        = p.ProductName,
                    Size               = p.Size,
                    Color              = p.Color,
                    UnitPrice          = p.UnitPrice,
                    AvailableQuantity  = p.AvailableQuantity,
                    IsActive           = p.IsActive,
                    ProductImage       = p.ProductImage,
                    ProductCategoryId  = p.ProductCategoryId,
                    CategoryName       = p.ProductCategory!.CategoryName
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductViewModel>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductCategory)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductViewModel
                {
                    ProductId          = p.ProductId,
                    ProductName        = p.ProductName,
                    Size               = p.Size,
                    Color              = p.Color,
                    UnitPrice          = p.UnitPrice,
                    AvailableQuantity  = p.AvailableQuantity,
                    IsActive           = p.IsActive,
                    ProductImage       = p.ProductImage,
                    ProductCategoryId  = p.ProductCategoryId,
                    CategoryName       = p.ProductCategory!.CategoryName
                })
                .FirstOrDefaultAsync();

            if (product == null) return NotFound();
            return product;
        }

        // GET: api/products/category/5
        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetProductsByCategory(int categoryId)
        {
            
            var products = await _context.Products
                .Include(p => p.ProductCategory)          
                .Where(p => p.ProductCategoryId == categoryId)
                .Select(p => new ProductViewModel
                {
                    ProductId          = p.ProductId,
                    ProductName        = p.ProductName,
                    Size               = p.Size,
                    Color              = p.Color,
                    UnitPrice          = p.UnitPrice,
                    AvailableQuantity  = p.AvailableQuantity,
                    IsActive           = p.IsActive,
                    ProductImage       = p.ProductImage,
                    ProductCategoryId  = p.ProductCategoryId,
                    CategoryName       = p.ProductCategory!.CategoryName
                })
                .ToListAsync();

            return Ok(products);
        }

        // POST: api/products
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProductViewModel>> PostProduct([FromForm] ProductUploadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var product = new Product
                {
                    ProductName       = dto.ProductName,
                    Size              = dto.Size,
                    Color             = dto.Color,
                    UnitPrice         = dto.UnitPrice,
                    AvailableQuantity = dto.AvailableQuantity,
                    IsActive          = dto.IsActive,
                    ProductCategoryId = dto.ProductCategoryId
                };

                if (dto.ImageFile != null && dto.ImageFile.Length > 0)
                    product.ProductImage = await SaveImageAsync(dto.ImageFile);

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProduct),
                    new { id = product.ProductId },
                    await LoadViewModel(product.ProductId));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProductViewModel>> PutProduct(int id, [FromForm] ProductUploadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();

                product.ProductName       = dto.ProductName;
                product.Size              = dto.Size;
                product.Color             = dto.Color;
                product.UnitPrice         = dto.UnitPrice;
                product.AvailableQuantity = dto.AvailableQuantity;
                product.IsActive          = dto.IsActive;
                product.ProductCategoryId = dto.ProductCategoryId;

                if (dto.ImageFile != null && dto.ImageFile.Length > 0)
                    product.ProductImage = await SaveImageAsync(dto.ImageFile);

                _context.Entry(product).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok(await LoadViewModel(id));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            // FIX: Guard against deleting products referenced by order history
            bool hasOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (hasOrders)
                return BadRequest(new
                {
                    message = "Cannot delete this product because it is referenced by existing orders. " +
                              "Set IsActive = false to deactivate it instead."
                });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Product deleted successfully" });
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var uploadsFolder = Path.Combine(webRoot, "Images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/Images/" + fileName;
        }

        private async Task<ProductViewModel?> LoadViewModel(int id)
        {
            return await _context.Products
                .Include(p => p.ProductCategory)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductViewModel
                {
                    ProductId          = p.ProductId,
                    ProductName        = p.ProductName,
                    Size               = p.Size,
                    Color              = p.Color,
                    UnitPrice          = p.UnitPrice,
                    AvailableQuantity  = p.AvailableQuantity,
                    IsActive           = p.IsActive,
                    ProductImage       = p.ProductImage,
                    ProductCategoryId  = p.ProductCategoryId,
                    CategoryName       = p.ProductCategory!.CategoryName
                })
                .FirstOrDefaultAsync();
        }
    }
}
