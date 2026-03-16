using Microsoft.EntityFrameworkCore;
using Tien_Final_2237.Data;
using Tien_Final_2237.Models;

namespace Tien_Final_2237.Repositories
{
    public class EFCategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public EFCategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

        public async Task AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            // Include products to handle related items
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                // Remove related products and their images to avoid FK constraint
                if (category.Products != null)
                {
                    foreach (var prod in category.Products.ToList())
                    {
                        if (!string.IsNullOrEmpty(prod.ImageUrl))
                        {
                            try
                            {
                                var fileName = prod.ImageUrl.Replace("/images/", "").TrimStart('/');
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                            }
                            catch
                            {
                                // ignore
                            }
                        }

                        _context.Products.Remove(prod);
                    }
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }
    }
}