using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace AssetManagementSystem.Repositories 
{
    public class RegisterationRepositoryImpl : IRegisterationRepository
    {
        // Field
        private readonly AssetManagementDbContext _context;

        // DI
        public RegisterationRepositoryImpl(AssetManagementDbContext context)
        {
            _context = context;
        }

        // Register user
        public async Task<ActionResult<UserRegistration>> CreateRegistration(UserRegistration user)
        {
            try
            {
                if (_context != null)
                {
                    await _context.UserRegistrations.AddAsync(user);
                    await _context.SaveChangesAsync();
                    return user;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return null;
        }

        // Get all user registrations
        public async Task<ActionResult<IEnumerable<UserRegistration>>> GetAllRegistrations()
        {
            if (_context != null)
            {
                return await _context.UserRegistrations.ToListAsync();
            }
            return null;
        }


        // Get user registration by ID
        public async Task<ActionResult<UserRegistration>> GetRegistrationById(int id)
        {
            if(_context != null)
            {
                await _context.UserRegistrations.FindAsync(id);
            }
            return null;
        }

        // Update user registration by id
        public async Task<ActionResult<UserRegistration>> UpdateRegistration(int id, UserRegistration user)
        {
            if(id != user.UId)
            {
                throw new ArgumentException("ID mismatch");
            }

            var existingUser = _context.UserRegistrations.Find(id);

            if(existingUser == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            _context.Entry(existingUser).CurrentValues.SetValues(user);
            await _context.SaveChangesAsync();

            return existingUser;
        }

        // Delete user registration by id
        public async Task DeleteRegistration(int id)
        {
            var user = await _context.UserRegistrations.FindAsync(id);
            if (user != null)
            {
                _context.UserRegistrations.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
    }
}
