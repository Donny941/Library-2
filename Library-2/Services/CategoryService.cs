using Library_2.Models.Entity;

namespace Library_2.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(
            AppDbContext context
            )
        {
            _context = context;
        }

    }
}
