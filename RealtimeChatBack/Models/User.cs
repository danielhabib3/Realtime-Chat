using System;
using System.Collections.Generic;

namespace RealtimeChat.Models
{
    public class User
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<string> Apps { get; set; } = new List<string>();
    }
}
