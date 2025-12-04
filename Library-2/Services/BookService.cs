using Library_2.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Reflection;

namespace Library_2.Services
{
    public class BookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Create(Book book)
        {
            try
            {

                await _context.Books.AddAsync(book);

                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {

                return false;
            }
        }


        public Book Get(Guid Id)
        {


            return this._context.Books.FirstOrDefault(b => b.Id == Id);
        }

        public Book GetByName(string Title)
        {
            return this._context.Books.FirstOrDefault(b => b.Title == Title);
        }


        public async Task<List<Book>> GetAll()
        {

            return await _context.Books
                .Include(b => b.Category)
                .ToListAsync();
        }

        public async Task<Book> GetById(Guid id)
        {
            return await _context.Books
                .Include(b => b.Category)
                .Include(b => b.BookRecord)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> Update(Book book)
        {
            try
            {
                _context.Books.Update(book);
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
                var book = await _context.Books
                    .Include(b => b.BookRecord)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book == null) return false;


                var hasActiveRent = book.BookRecord?.Any(r =>
                    r.ReturnedAt == DateTime.MinValue || r.ReturnedAt > DateTime.Now) ?? false;

                if (hasActiveRent)
                    return false;

                _context.Books.Remove(book);
                return await _context.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool Save()
        {
            if (this._context.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }
    }
}
