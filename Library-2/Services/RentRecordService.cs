using Library_2.Models.Entity;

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

    }
}
