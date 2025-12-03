using Library_2.Models.Entity;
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

        public Book Get(Guid Id)
        {
            // Getting Product

            return this._context.Books.FirstOrDefault(b => b.Id == Id);
        }

        public Book GetByName(string Title)
        {
            return this._context.Books.FirstOrDefault(b => b.Title == Title);
        }
        public List<Book> GetAll()
        {
            // select all
            return this._context.Books.ToList();
        }
    }
}
