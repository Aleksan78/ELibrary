using System.Collections.Generic;
using System.Linq;
using ELibrary.Models;

namespace ELibrary.Repositories
{
    public class UserRepository
    {
        private readonly AppContext _context;

        public UserRepository(AppContext context)
        {
            _context = context;
        }

        public User? GetById(int id) => _context.Users.FirstOrDefault(u => u.Id == id);

        public List<User> GetAll() => _context.Users.ToList();

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }

        public void UpdateName(int id, string newFirstName)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.FirstName = newFirstName;
                _context.SaveChanges();
            }
        }
    }
}
