using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;
using BankWebAPI.Services;

namespace BankWebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<User> GetUsers()
        {
            return _context.Users.ToList();
        }

        public User? GetUserById(int userId)
        {
            return _context.Users.FirstOrDefault(u => u.Id == userId);
        }

        public User CreateUser(UserDto userDto)
        {
            var user = new User
            {
                FirstName = userDto.FirstName!,
                LastName = userDto.LastName!
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public void UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }

        public bool DeleteUser(int userId)
        {
            var user = GetUserById(userId);
            if (user == null) return false;

            DeleteUser(user);
            return true;
        }

        public void DeleteUser(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}