using Microsoft.AspNetCore.SignalR;
using RealtimeChat.Models;
using RealtimeChat.Repositories;

namespace RealtimeChat.Hubs
{
    public class ChatHub : Hub
    {
        private readonly UsersRepository _usersRepo;

        public ChatHub(UsersRepository usersRepo)
        {
            _usersRepo = usersRepo;
        }

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        public async Task SendUsers(User[] users)
        {
            await Clients.All.SendAsync("ReceiveUsers", users);
        }

        // Return the list of users to the caller
        public async Task GetUsers()
        {
            var users = _usersRepo.GetAll();
            await Clients.All.SendAsync("ReceiveUsers", users);
        }

        // Add a new user and notify all clients
        public async Task AddUser(User user)
        {
            _usersRepo.Add(user);
            await Clients.All.SendAsync("UserAdded", user);
        }

        public async Task RemoveUser(string email)
        {
            var user = _usersRepo.GetAll().FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                _usersRepo.Remove(user);
                await Clients.All.SendAsync("UserRemoved", email);
            }
        }
    }
}
