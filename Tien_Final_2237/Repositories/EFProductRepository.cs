using Microsoft.EntityFrameworkCore;
using Tien_Final_2237.Data;
using Tien_Final_2237.Models;

namespace Tien_Final_2237.Repositories
{
    public class EFProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public EFProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            // Include Category để hiển thị tên danh mục của sản phẩm
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // delete image file if exists
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    try
                    {
                        var fileName = product.ImageUrl.Replace("/images/", "").TrimStart('/');
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                        if (File.Exists(filePath)) File.Delete(filePath);
                    }
                    catch
                    {
                        // ignore file delete errors
                    }
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}