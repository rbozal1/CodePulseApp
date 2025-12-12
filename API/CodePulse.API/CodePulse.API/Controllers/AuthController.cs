using CodePulse.API.Models.DTO;
using CodePulse.API.Repos.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager,
            ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }
        //POST: {apibaseurl}/api/auth/login
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            //check email
            var identityUser = await userManager.FindByEmailAsync(request.Email);

            if (identityUser is not null)
            {
                //check password
                var checkPasswordResult = await userManager.CheckPasswordAsync(identityUser, request.Password);
                if (checkPasswordResult)
                {
                    var roles =  await userManager.GetRolesAsync(identityUser);
                    //Create a Token and response
                    var jwtToken = tokenRepository.CreateJwtToken(identityUser, roles.ToList());
                    
                    

                    var response = new LoginResponseDto()
                    {
                        
                        Email = request.Email,
                        Roles = roles.ToList(),
                        
                    };
                    Response.Cookies.Append("access_token", jwtToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                    });

                    return Ok(response);
                }
                
            }
            ModelState.AddModelError("", "Invalid password");
            return ValidationProblem(ModelState);
        }
        //POST: {apibaseurl}/api/auth/register
        [HttpPost]
        [Route("register")]


        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            // Create Identity object

            var user = new IdentityUser
            {
                UserName = request.Email?.Trim(),
                Email = request.Email?.Trim()
            };

            // Create user 
            var identityResult = await userManager.CreateAsync(user, request.Password);

            if (identityResult.Succeeded)
            {
                // Add role to user(reader)
                identityResult = await userManager.AddToRoleAsync(user, "reader");

                if (identityResult.Succeeded)
                {
                    return Ok("User registered successfully");
                }

            }
            else
            {
                if (identityResult.Errors.Any())
                {
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }


            }

            return ValidationProblem(ModelState);
        }

        [Authorize]
        [HttpGet]
        [Route("me")]
        // GET: {apibaseurl}/api/auth/me
        public IActionResult UserDetails()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
             
                return Unauthorized();
            }
            var response = new LoginResponseDto()
            {
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Roles = User.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList()
            };
            return Ok(response);
        }

        [HttpPost]
        [Route("logout")]
        public IActionResult Logout()
        {
            // Overrite the previous cookie
            Response.Cookies.Append("access_token", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(-1)
            });
            return Ok();
        }
    }
}

