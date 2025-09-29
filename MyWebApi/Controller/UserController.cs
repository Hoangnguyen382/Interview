using Microsoft.AspNetCore.Mvc;
using MyWebApi.Interface.IService;
using MyWebApi.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Google.Apis.Auth;
using MyWebApi.Interface.IRepository;

namespace MyWebApi.Controller
{    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public UserController(IUserService userService, IConfiguration configuration, IUserRepository userRepository)
        {
            _userService = userService;
            _configuration = configuration;
            _userRepository = userRepository;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDTO user)
        {
            try
            {
                var result = await _userService.CreateUserAsync(user);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail(string token)
        {
            try
            {
                var result = await _userService.VerifyEmailAsync(token);
                if (result != null)
                {
                    return Ok("Email verified successfully");
                }
                else
                {
                    return BadRequest("Invalid token");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginDTO loginDTO)
        {
            try
            {
                var token = await _userService.LoginAsync(loginDTO);
                if (token == null)
                {
                    return BadRequest("Invalid email or password");
                }
                return Ok(token);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
    }
}