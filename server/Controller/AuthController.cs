using API.DTOs;
using API.Models;
using API.ProjectData;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        
        private readonly TokenService _tokenService;
        private readonly DataContext _context;
        public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            TokenService tokenService, DataContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService=tokenService;
           // _roleManager= roleManager;
            _context = context;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto ud)
        {
            try
            {
                var userExists = await _context.MUser.AnyAsync(x=>x.Username==ud.Username);
                if (userExists != false)
                {
                    return BadRequest("Username is already taken.");
                }

                var user = new MUser
                {
                    Username = ud.Username,
                    Email = ud.Email,
                    Password = ud.Password,
                };


                var role = new UserRole
                {
                    MUser=user,
                    RoleId=3
                };
                await _context.MUser.AddAsync(user);
                await _context.UserRole.AddAsync(role);
                await _context.SaveChangesAsync();
                return Ok("User registered successfully");
            }
            catch
            {
                throw;
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            try
            {
                var user = await _context.MUser.FirstOrDefaultAsync(x => x.Username == loginDto.Username && x.Password == loginDto.Password);

                if (user == null)
                {
                    return Unauthorized("Invalid username");
                }





                // If login is successful, we will create and return a token later.
                return new UserDto
                {
                    Username = user.Username,
                    Token = _tokenService.CreateToken(user)
                };
            }
            catch
            {
                throw;
            }
            
        }


    }
}
