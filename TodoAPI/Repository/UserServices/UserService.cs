using TodoAPI.Domain.Data;
using TodoAPI.Domain.Models.UserModels;

namespace TodoAPI.Repository.UserServices
{
    public class UserService(TodoContext _context) : IUserService
    {
        public bool DeleteUser(Guid id)
        {

            User? u = _context.Users.FirstOrDefault(u => u.Id == id);

            if (u == null)
            {
                throw new Exception("Aucun utilisateur avec cet id !");
            }

            _context.Users.Remove(u);
            _context.SaveChanges();
            return true;
        }

        public User? GetUserById(Guid id)
        {
            User? u = _context.Users.FirstOrDefault(u => u.Id == id);

            if (u == null)
            {
                throw new Exception("Aucun utilisateur avec cet id !");
            }

            return u;
        }

        public bool UpdateUser(UpdateUser user, Guid id)
        {
            User? u = _context.Users.FirstOrDefault(u => u.Id == id);

            if (u == null)
            {
                throw new Exception("Aucun utilisateur avec cet id !");
            }

            u.Email = user.Email;

            _context.SaveChanges();
            return true;
        }
    }
}