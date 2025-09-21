using RoomApi.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApi.Applications.DTOs
{
    public class UserLoginResponseDTO // Response dto
    {
        // public string Username { get; set; } = default!;
        // public Role Role { get; set; } = default!;
        public string Token { get; set; } = default!;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; } = 7200; //
    }
}
