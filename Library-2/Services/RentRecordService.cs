using Library_2.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace Library_2.Services
{
    public class RentRecordService
    {
        private readonly AppDbContext _context;

        public RentRecordService(
            AppDbContext context
            )
        {
            _context = context;
        }
        public async Task<List<RentRecord>> GetAll()
        {
            return await _context.RentRecords
                .Include(r => r.User)
                .Include(r => r.Book)
                .ToListAsync();
        }
    }
}
