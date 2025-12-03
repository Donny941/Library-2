using Library_2.Models.Entity;

namespace Library_2.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(
            AppDbContext context
            )
        {
            _context = context;
        }

        public bool CreateAccount(User user)
        {


            this._context.Users.Add(user);

            return this.Save();
        }

        public User Login(User user)
        {
            return this._context.Users.FirstOrDefault(
            u => u.Email == user.Email && u.Password == user.Password
             );
        }

        public bool Save()
        {
            // save changes
            if (this._context.SaveChanges() > 0)
            {
                return true;
            }
            return false;
        }
    }
}
