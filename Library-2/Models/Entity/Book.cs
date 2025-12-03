using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Library_2.Models.Entity
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Plot { get; set; }
        [Required]
        [Url]
        public string CoverUrl { get; set; }
        [Required]
        public DateTime ReleaseDate { get; set; }

        public bool IsAvalable { get; set; }
        public DateTime CreatedAt { get; set; }

        [Required]
        public Guid CategoryId { get; set; }



        [ValidateNever]
        public Category Category { get; set; }

        [ValidateNever]
        public ICollection<RentRecord> BookRecord { get; set; }

    }
}
