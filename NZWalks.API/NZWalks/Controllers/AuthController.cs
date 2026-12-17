using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Models.DTO;
using NZWalks.Repositories;

namespace NZWalks.Controllers;

[Route ("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> userManager;
    private readonly ITokenRepository tokenRepository;

    public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
    {
        this.userManager = userManager;
        this.tokenRepository = tokenRepository;
    }
    
    // POST: api/Auth/Register
    [HttpPost]
    [Route("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
    {
        var identityUser = new IdentityUser
        {
            UserName = registerRequestDto.Username,
            Email = registerRequestDto.Username
        };
        
        var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);
        
        if(identityResult.Succeeded)
        {
            // Add roles to this User
            if(registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
            {
                await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);

                if (identityResult.Succeeded)
                {
                    return Ok("User registered successfully, Please Login");
                }
            }
        }
        
        return BadRequest("Something went wrong, Please register again");
    }
    
    // POST: api/Auth/Login
    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
    {
        var user = await userManager.FindByEmailAsync(loginRequestDto.Username);

        if (user != null)
        {
            var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);

            if (checkPasswordResult)
            {
                //Get Roles for this user
                var roles = await userManager.GetRolesAsync(user);

                if (roles != null)
                {
                    // Create Token
                    var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());
                    
                    var response = new LoginResponseDto
                    {
                        JwtToken = jwtToken
                    };
                    
                    return Ok(response);
                }
            }
        }
        
        return BadRequest("Username or password is incorrect, Please try again");
    }
}