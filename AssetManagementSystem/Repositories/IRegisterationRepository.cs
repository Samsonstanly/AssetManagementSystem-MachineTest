using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Repositories
{
    public interface IRegisterationRepository
    {
        // Register user
        Task<ActionResult<UserRegistration>> CreateRegistration(UserRegistration user);

        // Get all user registrations
        Task<ActionResult<IEnumerable<UserRegistration>>> GetAllRegistrations();

        // Get a specific user registration by ID
        Task<ActionResult<UserRegistration>> GetRegistrationById(int id);

        // Update a user registration by id
        Task<ActionResult<UserRegistration>> UpdateRegistration(int id,UserRegistration user);

        // Delete a user registration by id
        Task DeleteRegistration(int id);
    }
}
