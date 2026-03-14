using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public interface IRegistrationService
    {
        Task<ActionResult<UserRegistration>> CreateRegistration(UserRegistration user);

        Task<ActionResult<IEnumerable<UserRegistration>>> GetAllRegistrations();

        Task<ActionResult<UserRegistration>> GetRegistrationById(int id);

        Task<ActionResult<UserRegistration>> UpdateRegistration(int id, UserRegistration user);

        Task DeleteRegistration(int id);
    }
}
