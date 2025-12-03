using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library_2.Models.Entity
{
    public class RentRecord
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime RentAt { get; set; }
        public DateTime ReturnedAt { get; set; }


        public Guid? UserId { get; set; }

        public User User { get; set; }
        public Guid BookId { get; set; }

        public Book Book { get; set; }


    }
}
