using Library_2.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Library_2.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAll()
        {
            return await _context.Categorys
                .Include(c => c.Books)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category> GetById(Guid id)
        {
            return await _context.Categorys
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> Create(Category category)
        {
            try
            {
                category.Id = Guid.NewGuid();
                category.CreatedAt = DateTime.Now;
                _context.Categorys.Add(category);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Update(Category category)
        {
            try
            {
                _context.Categorys.Update(category);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Delete(Guid id)
        {
            try
            {
                var category = await _context.Categorys
                    .Include(c => c.Books)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null) return false;

                // Controlla se ci sono libri associati
                if (category.Books != null && category.Books.Any())
                    return false;

                _context.Categorys.Remove(category);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}