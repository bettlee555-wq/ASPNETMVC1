using ASPNETMVC.Models;
using ASPNETMVC.Repositories;
using System.Linq;

namespace ASPNETMVC.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<Product>> GetAllProducts()
        {
            List<Product> products = await _productRepository.GetAll();

            List<Product> filteredProducts = products
               // .Where(p => p.Price <= 50000)
                .ToList();

            return filteredProducts;
        }

        public async Task AddProduct(Product product)
        {
            await _productRepository.Add(product);
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _productRepository.GetById(id);
        }

        public async Task UpdateProduct(Product product)
        {
            await _productRepository.Update(product);
        }

        public async Task DeleteProduct(int id)
        {
            Product? product = await _productRepository.GetById(id);

            if (product == null)
            {
                return;
            }

            await _productRepository.Delete(product);
        }
    }
}