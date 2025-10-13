using API.Models;

namespace API.Repositories
{
    public interface ICartRepository
    {
        Task<ShoppingCart> GetCartAsync(string cartId);
        Task<ShoppingCart> UpdateCartAsync(ShoppingCart cart);
        Task<bool> DeleteCartAsync(string cartId);
    }
}