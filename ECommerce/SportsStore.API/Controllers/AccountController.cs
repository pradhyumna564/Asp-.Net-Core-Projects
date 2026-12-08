using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportsStore.API.DTOS;
using SportsStore.API.Errors;
using SportsStore.API.Extensions;
using SportsStore.Core.Entities.Identity;
using SportsStore.Core.Interfaces;
using System.Security.Claims;

namespace SportsStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenServices _tokenServices;
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenServices tokenServices)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenServices = tokenServices;
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            if(await _userManager.FindByEmailAsync(registerDTO.Email) != null)
            {
                return BadRequest(new ApiResponse(400, "Email address is in use"));
            }

            var user =new AppUser
            {
               DisplayName = registerDTO.DisplayName,
               Email = registerDTO.Email,
               UserName = registerDTO.Email
            };
            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse(400));
            }
            await _userManager.AddToRoleAsync(user, Roles.Customer);
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenServices.CreateToken(user, roles);

            return user.ToUserDTO(token);
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
           var user = await _userManager.FindByEmailAsync(loginDTO.Email);
           if(user == null) 
           {
                return Unauthorized(new ApiResponse(401));
           }
           var result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, false);
            if (!result.Succeeded)
            {
                return Unauthorized(new ApiResponse(401));
            }
           
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenServices.CreateToken(user, roles);

            return user.ToUserDTO(token);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var email =  User.FindFirstValue(ClaimTypes.Email);
            if (email == null)
            {
                return Unauthorized(new ApiResponse(401));
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return Unauthorized(new ApiResponse(401));
            }
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenServices.CreateToken(user, roles);

            return user.ToUserDTO(token);
        }
    }
}
