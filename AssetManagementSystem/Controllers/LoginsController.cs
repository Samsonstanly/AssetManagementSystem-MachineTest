using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace AssetManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        // FIELD
        private readonly ILoginService _loginService;
        private readonly IConfiguration _config;


        // DI
        public LoginsController(ILoginService loginService, IConfiguration config)
        {
            _loginService = loginService;
            _config = config;
        }

        // REGISTER
        [HttpPost("Register")]

        public async Task<ActionResult<Login>> RegisterUser(Login login)
        {
            var result = await _loginService.RegisterUser(login);

            if (result == null)
            {
                return BadRequest("User registration failed");
            }

            return Ok(result);
        }

        // LOGIN
        [AllowAnonymous]
        [HttpGet("{username}/{password}")] // /api/Logins/Sanjay/san@123
        public async Task<IActionResult> Login(string username, string password)
        {
            IActionResult response = Unauthorized();

            // Await the async service call
            var result = await _loginService.ValidateUser(username, password);

            // Extract the Login object from ActionResult
            var dbUser = result.Value; // or result.Result if using ActionResult<Login>

            if (dbUser != null)
            {
                var tokenString = GenerateJwtToken(dbUser);

                response = Ok(new
                {
                    uname = dbUser.Username,
                    token = tokenString
                });
            }

            return response;
        }

        private string GenerateJwtToken(Login user)
        {
            //1.security key -- appsetting
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            //2define algorithm
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //3 jwt token
            var token = new JwtSecurityToken(_config["Jwt:Issuer"], null,
                expires: DateTime.Now.AddMinutes(20), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
