using ClothShopManagement_API.Data;
using ClothShopManagement_API.Models;
using ClothShopManagement_API.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClothShopManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public OrdersController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ── GET: api/orders ───────────────────────────────────────────────────
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .ToListAsync();
            return Ok(orders);
        }

        // ── GET: api/orders/5 ─────────────────────────────────────────────────
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductCategory)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound(new { message = $"Order with ID {id} not found" });

            return Ok(order);
        }

       
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<CreateOrderResponse>> PostOrder(
            [FromForm] CreateOrderFormRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Manual null/empty check for OrderItems (nullable string)
            if (string.IsNullOrWhiteSpace(request.OrderItems))
                return BadRequest(new { message = "OrderItems is required. Example: {\"ProductId\":1,\"Quantity\":2}" });

            // Parse OrderItems — auto-wrap single object into array if needed
            var parseResult = ParseOrderItems(request.OrderItems);
            if (parseResult.Error != null)
                return BadRequest(new { message = parseResult.Error });

            try
            {
                // Save image if provided
                string? imagePath = null;
                if (request.CustomerImage != null && request.CustomerImage.Length > 0)
                    imagePath = await SaveImageAsync(request.CustomerImage);

                var orderItemsJson = JsonSerializer.Serialize(parseResult.Items);

                var spResult = await ExecuteStoredProcedure(
                    null, request.CustomerName, request.ContactNumber,
                    request.ContactAddress, orderItemsJson);

                if (spResult == null)
                    return StatusCode(500, new { message = "Order could not be created" });

                // Update optional fields
                await UpdateOrderOptionalFields(
                    spResult.OrderId, request.OrderDate, request.AcceptTerms, imagePath);

                return Ok(await BuildResponse(spResult.OrderId, "Order created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }

  
        [HttpPost("json")]
        [Consumes("application/json")]
        public async Task<ActionResult<CreateOrderResponse>> PostOrderJson(
            [FromBody] CreateOrderJsonRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.OrderItems == null || request.OrderItems.Count == 0)
                return BadRequest(new { message = "OrderItems cannot be empty" });

            try
            {
                var orderItemsJson = JsonSerializer.Serialize(request.OrderItems);

                var spResult = await ExecuteStoredProcedure(
                    null, request.CustomerName, request.ContactNumber,
                    request.ContactAddress, orderItemsJson);

                if (spResult == null)
                    return StatusCode(500, new { message = "Order could not be created" });

                await UpdateOrderOptionalFields(
                    spResult.OrderId, request.OrderDate, request.AcceptTerms, null);

                return Ok(await BuildResponse(spResult.OrderId, "Order created successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }

       
        [HttpPut("json/{id}")]
        [Consumes("application/json")]
        public async Task<ActionResult<CreateOrderResponse>> PutOrderJson(
            int id, [FromBody] CreateOrderJsonRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.OrderItems == null || request.OrderItems.Count == 0)
                return BadRequest(new { message = "OrderItems cannot be empty" });

            try
            {
                var orderItemsJson = JsonSerializer.Serialize(request.OrderItems);

                var spResult = await ExecuteStoredProcedure(
                    id, request.CustomerName, request.ContactNumber,
                    request.ContactAddress, orderItemsJson);

                if (spResult == null)
                    return StatusCode(500, new { message = "Order could not be updated" });

                await UpdateOrderOptionalFields(
                    id, request.OrderDate, request.AcceptTerms, null,
                    preserveExisting: true);

                return Ok(await BuildResponse(id, "Order updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        // ── PUT: api/orders/5  (multipart/form-data) ──────────────────────────
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<CreateOrderResponse>> PutOrder(
            int id, [FromForm] CreateOrderFormRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(request.OrderItems))
                return BadRequest(new { message = "OrderItems is required. Example: {\"ProductId\":1,\"Quantity\":2}" });

            var parseResult = ParseOrderItems(request.OrderItems);
            if (parseResult.Error != null)
                return BadRequest(new { message = parseResult.Error });

            try
            {
                string? imagePath = null;
                if (request.CustomerImage != null && request.CustomerImage.Length > 0)
                    imagePath = await SaveImageAsync(request.CustomerImage);

                var orderItemsJson = JsonSerializer.Serialize(parseResult.Items);

                var spResult = await ExecuteStoredProcedure(
                    id, request.CustomerName, request.ContactNumber,
                    request.ContactAddress, orderItemsJson);

                if (spResult == null)
                    return StatusCode(500, new { message = "Order could not be updated" });

                // Keep existing image if no new one provided
                var existingOrder = await _context.Orders.FindAsync(id);
                var finalImagePath = imagePath ?? existingOrder?.CustomerImagePath;

                await UpdateOrderOptionalFields(
                    id, request.OrderDate, request.AcceptTerms, finalImagePath,
                    preserveExisting: imagePath == null);

                return Ok(await BuildResponse(id, "Order updated successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        // ── DELETE: api/orders/5 ──────────────────────────────────────────────
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderDetails)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null)
                    return NotFound(new { message = $"Order with ID {id} not found" });

                // Restore stock
                foreach (var detail in order.OrderDetails)
                {
                    var product = await _context.Products.FindAsync(detail.ProductId);
                    if (product != null)
                    {
                        product.AvailableQuantity += detail.OrderQuantity;
                        _context.Entry(product).State = EntityState.Modified;
                    }
                }

                _context.OrderDetails.RemoveRange(order.OrderDetails);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Order deleted successfully" });
            }
            catch (Exception ex)
            {
                try { await transaction.RollbackAsync(); } catch { }
                return BadRequest(new { message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        // ── Private: Parse OrderItems string ─────────────────────────────────
        private static (List<OrderItemRequest>? Items, string? Error) ParseOrderItems(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return (null, "OrderItems is required. Example: {\"ProductId\":1,\"Quantity\":2}");

            var trimmed = raw.Trim();

            // Auto-wrap single object into array
            if (trimmed.StartsWith("{"))
                trimmed = "[" + trimmed + "]";

            // Auto-wrap comma-separated objects into array
            if (!trimmed.StartsWith("["))
                trimmed = "[" + trimmed + "]";

            try
            {
                var items = JsonSerializer.Deserialize<List<OrderItemRequest>>(
                    trimmed,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (items == null || items.Count == 0)
                    return (null, "OrderItems cannot be empty");

                // Validate each item
                foreach (var item in items)
                {
                    if (item.ProductId <= 0)
                        return (null, "Each item must have a valid ProductId");
                    if (item.Quantity <= 0)
                        return (null, "Each item must have Quantity of at least 1");
                }

                return (items, null);
            }
            catch
            {
                return (null, "OrderItems is not valid JSON. Example: {\"ProductId\":1,\"Quantity\":2}");
            }
        }

        // ── Private: Call sp_SaveOrder ────────────────────────────────────────
        private async Task<SpOrderResult?> ExecuteStoredProcedure(
            int? orderId, string customerName, string contactNumber,
            string contactAddress, string orderItemsJson)
        {
            var results = await _context.Database
                .SqlQueryRaw<SpOrderResult>(
                    "EXEC sp_SaveOrder @p0, @p1, @p2, @p3, @p4",
                    orderId == null ? DBNull.Value : (object)orderId,
                    customerName,
                    contactNumber,
                    contactAddress,
                    orderItemsJson)
                .ToListAsync();

            return results.FirstOrDefault();
        }

        // ── Private: Update optional order fields ─────────────────────────────
        private async Task UpdateOrderOptionalFields(
            int orderId, DateTime? orderDate, bool acceptTerms,
            string? imagePath, bool preserveExisting = false)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return;

            order.OrderDate = orderDate ?? DateTime.UtcNow;
            order.AcceptTerms = acceptTerms;

            if (!preserveExisting)
                order.CustomerImagePath = imagePath;

            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        // ── Private: Save image file ──────────────────────────────────────────
        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            var webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            var folder = Path.Combine(webRoot, "CustomerImages");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(folder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/CustomerImages/" + fileName;
        }

        // ── Private: Build full response ──────────────────────────────────────
        private async Task<CreateOrderResponse> BuildResponse(int orderId, string message)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductCategory)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            return new CreateOrderResponse
            {
                OrderId = order!.OrderId,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer!.CustomerName,
                ContactNumber = order.Customer.ContactNumber,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate,
                AcceptTerms = order.AcceptTerms,
                CustomerImagePath = order.CustomerImagePath,
                Message = message,
                OrderItems = order.OrderDetails.Select(od => new CreatedOrderItem
                {
                    OrderDetailsId = od.OrderDetailsId,
                    ProductId = od.ProductId,
                    ProductName = od.Product!.ProductName,
                    CategoryName = od.ProductCategory!.CategoryName,
                    Quantity = od.OrderQuantity,
                    Unit = od.OrderUnit,
                    UnitPrice = od.UnitPrice,
                    Amount = od.Amount
                }).ToList()
            };
        }
    }
}