using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterationsController : ControllerBase
    {
        // FIELD
        private readonly IRegistrationService _registrationService;


        // DI
        public RegisterationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        // CREATE
        [HttpPost]
        public async Task<ActionResult<UserRegistration>> CreateRegistration(UserRegistration user)
        {
            var result = await _registrationService.CreateRegistration(user);

            if (result == null)
            {
                return BadRequest("Registration failed");
            }

            return Ok(result);
        }

        // READ ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserRegistration>>> GetAllRegistrations()
        {
            var users = await _registrationService.GetAllRegistrations();

            if (users == null)
            {
                return NotFound();
            }

            return Ok(users);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<UserRegistration>> GetRegistrationById(int id)
        {
            var user = await _registrationService.GetRegistrationById(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult<UserRegistration>> UpdateRegistration(int id, UserRegistration user)
        {
            try
            {
                var updatedUser = await _registrationService.UpdateRegistration(id, user);
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            await _registrationService.DeleteRegistration(id);
            return Ok("User deleted successfully");
        }
    }
}
