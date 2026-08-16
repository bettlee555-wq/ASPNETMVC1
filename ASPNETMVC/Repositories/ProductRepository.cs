using ASPNETMVC.Models;
using ASPNETMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace ASPNETMVC.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _db;

        public ProductRepository(ProductDbContext db)
        {
            _db = db;
        }

        public async Task<List<Product>> GetAll()
        {
            return await _db.Products.ToListAsync();
        }


        public async Task Add(Product product)
        {
            await _db.Products.AddAsync(product);

            await _db.SaveChangesAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _db.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Update(Product product)
        {
            _db.Products.Update(product);

            await _db.SaveChangesAsync();
        }

        public async Task Delete(Product product)
        {
            _db.Products.Remove(product);

            await _db.SaveChangesAsync();
        }
    }
}