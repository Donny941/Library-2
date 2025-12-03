using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Library_2.Models.Entity
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Nickname { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        public bool IsAdmin { get; set; }


        public ICollection<RentRecord>? RentedBook { get; set; }



    }
}
