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



        public async Task RentBook(Guid bookId, Guid userId)
        {

            var isBookCurrentlyRented = await _context.RentRecords
                .AnyAsync(r => r.BookId == bookId && r.ReturnedAt == DateTime.MinValue);

            if (isBookCurrentlyRented)
            {
                throw new InvalidOperationException("This book is currently unavailable.");
            }


            var rentRecord = new RentRecord
            {
                Id = Guid.NewGuid(),
                BookId = bookId,
                UserId = userId,
                RentAt = DateTime.Now,
                ReturnedAt = DateTime.MinValue
            };

            _context.RentRecords.Add(rentRecord);
            await _context.SaveChangesAsync();
        }

        public async Task ReturnBook(Guid rentId, Guid returningUserId)
        {
            var rentRecord = await _context.RentRecords
                .FirstOrDefaultAsync(r => r.Id == rentId);

            if (rentRecord == null)
            {
                throw new InvalidOperationException("Rental record not found.");
            }

            if (rentRecord.UserId != returningUserId)
            {
                throw new InvalidOperationException("You are not authorized to return this book.");
            }


            if (rentRecord.ReturnedAt != DateTime.MinValue)
            {
                throw new InvalidOperationException("This book has already been returned.");
            }


            rentRecord.ReturnedAt = DateTime.Now;


            await _context.SaveChangesAsync();
        }
    }
}
