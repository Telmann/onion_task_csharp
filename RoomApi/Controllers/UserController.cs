using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoomApi.Applications.Interfaces;
using RoomApi.Domain.Models;
using RoomApi.Domain.Models.Enums;

namespace RoomApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            try
            {
                var user = await _userService.UserLoginAsync(username, password);
                return Ok(user);
            }
            catch (NotImplementedException)
            {
                return BadRequest("User not found!");
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser(string username, string password, Role role)
        {
            try
            {
                var user = await _userService.RegisterUserAsync(username, password, role);
                return Ok(user);
            }
            catch (NotImplementedException)
            {
                return BadRequest("User already exist!");
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser(string username)
        {
            try
            {
                await _userService.DeleteUserAsync(username);
                return Ok();
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}
