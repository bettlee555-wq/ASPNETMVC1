using ASPNETMVC.Models;

namespace ASPNETMVC.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();

        Task Add(Product product);

        Task<Product?> GetById(int id);

        Task Update(Product product);

        Task Delete(Product product);
    }
}



