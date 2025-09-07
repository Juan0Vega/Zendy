using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Product?> GetByIdAsync(Guid id) => await _repository.GetByIdAsync(id);
        public async Task AddAsync(Product product) => await _repository.AddAsync(product);
        public async Task UpdateAsync(Product product) => await _repository.UpdateAsync(product);
        public async Task DeleteAsync(Guid id) => await _repository.DeleteAsync(id);
    }
}
