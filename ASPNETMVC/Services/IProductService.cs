using ASPNETMVC.Models;

namespace ASPNETMVC.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProducts();

        Task AddProduct(Product product);

        Task<Product?> GetProductById(int id);

        Task UpdateProduct(Product product);

        Task DeleteProduct(int id);
    }
}