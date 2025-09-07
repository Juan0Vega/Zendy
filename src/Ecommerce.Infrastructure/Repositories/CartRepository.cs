using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly EcommerceDbContext _repository;
        public CartRepository(EcommerceDbContext repository) 
        {
            _repository = repository;
        }

        public async Task AddAsync(Cart cart)
        {
            _repository.Carts.Add(cart);
            await _repository.SaveChangesAsync();
        }

        public Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<Cart?> GetByUserIdAsync(Guid userId)
        {
            var cart = await _repository.Carts.FirstOrDefaultAsync(x => x.Id == userId);
            return cart;
        }

        public Task UpdateAsync(Cart cart)
        {
            throw new NotImplementedException();
        }
    }
}
