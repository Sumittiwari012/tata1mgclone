
using API.DTOs;
using API.Models;
using API.ProjectData;
using API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly ICartRepository _cartRepository;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(DataContext context, ICartRepository cartRepository, UserManager<AppUser> userManager)
        {
            _context = context;
            _cartRepository = cartRepository;
            _userManager = userManager;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(OrderDto orderDto)
        {
            // 1. Get the user's cart from Redis
            var cart = await _cartRepository.GetCartAsync(orderDto.CartId);
            if (cart == null || cart.Items.Count == 0)
            {
                return BadRequest("Cart is empty");
            }

            // 2. Get the currently logged-in user
            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Email == User.FindFirstValue(ClaimTypes.Name));

            // 3. Map CartItems to OrderItems
            var items = new List<OrderItem>();
            foreach (var item in cart.Items)
            {
                items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    ImageUrl = item.ImageUrl
                });
            }

            // 4. Calculate the subtotal
            var subtotal = items.Sum(item => item.Price * item.Quantity);

            // 5. Create the new order object
            var order = new Order
            {
                BuyerId = user.Email,
                OrderItems = items,
                Subtotal = subtotal
            };

            // 6. Add the order to the main database
            _context.Orders.Add(order);
            var result = await _context.SaveChangesAsync() > 0;

            // 7. If saving is successful, delete the temporary cart
            if (result)
            {
                await _cartRepository.DeleteCartAsync(orderDto.CartId);
                return CreatedAtAction(nameof(CreateOrder), new { id = order.Id }, order);
            }

            return BadRequest("Problem creating order");
        }
    }
}