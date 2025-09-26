using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecurityApiKey.Interfaces;
using SecurityApiKey.Models;

namespace SecurityApiKey.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : Controller
    {
        [HttpPost("CreateApiKey")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Post(
        [FromBody] CreateApiKeyRequest request,
        [FromServices] UserManager<User> userManager,
        [FromServices] IJwtProvider jwtProvider)
        {
            var user = await userManager.FindByNameAsync(request.UserName);
            if (user == null)
                return Conflict("User doesnt exist");
            var token = jwtProvider.GenerateTokenAsync(user, 20, "User");
            return Ok(token);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request,
            [FromServices] UserManager<User> userManager,
            [FromServices] IJwtProvider jwtProvider)
        {
            var user = await userManager.FindByNameAsync(request.UserName);
            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
                return Unauthorized("Invalid credentials");
            var role = await userManager.IsInRoleAsync(user, "Admin") ? "Admin" : "User";
            var token = jwtProvider.GenerateTokenAsync(user, 1000, role);
            return Ok(token);
        }
    }
}
