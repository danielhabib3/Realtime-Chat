using System;
using System.Collections.Generic;
using System.Linq;
using RealtimeChat.Models;

namespace RealtimeChat.Repositories
{
    public class UsersRepository
    {
        private readonly List<User> _users = new List<User>();

        public UsersRepository()
        {
            // Seed with some example users
            _users.Add(new User
            {
                Email = "alice@example.com",
                Role = "admin",
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                Apps = new List<string> { "chat", "dashboard" }
            });

            _users.Add(new User
            {
                Email = "bob@example.com",
                Role = "user",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                Apps = new List<string> { "chat" }
            });
        }

        public IEnumerable<User> GetAll() => _users.AsReadOnly();

        public void Add(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(user.Email)) throw new ArgumentException("Email is required", nameof(user));

            user.CreatedAt = user.CreatedAt == default ? DateTime.UtcNow : user.CreatedAt;
            _users.Add(user);
        }
        
        public void Remove(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            _users.Remove(user);
        }
    }
}
