using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services
{
    public class CartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(ICartRepository cartRepository, IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        public async Task<Cart> GetCartAsync(Guid userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepository.AddAsync(cart);
            }
            return cart;
        }

        public async Task AddToCartAsync(Guid userId, Guid productId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var product = await _productRepository.GetByIdAsync(productId)
                          ?? throw new Exception("Producto no encontrado");

            cart.AddItem(product, quantity);

            await _cartRepository.UpdateAsync(cart);
        }

        public async Task RemoveFromCartAsync(Guid userId, Guid productId)
        {
            var cart = await GetCartAsync(userId);
            cart.RemoveItem(productId);
            await _cartRepository.UpdateAsync(cart);
        }

        public async Task<decimal> GetTotalAsync(Guid userId)
        {
            var cart = await GetCartAsync(userId);
            return cart.GetTotal();
        }
    }
}
