using System.ComponentModel.DataAnnotations;

namespace Library_2.Models.Entity
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
