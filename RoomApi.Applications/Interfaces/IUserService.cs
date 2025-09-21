using RoomApi.Applications.DTOs;
using RoomApi.Domain.Models;
using RoomApi.Domain.Models.Enums;


namespace RoomApi.Applications.Interfaces
{
    public interface IUserService
    {
        public Task<User> RegisterUserAsync(string username, string password, Role role);
        public Task<UserLoginResponseDTO> UserLoginAsync(string username, string password);
        public Task DeleteUserAsync(string username);
    }
}
