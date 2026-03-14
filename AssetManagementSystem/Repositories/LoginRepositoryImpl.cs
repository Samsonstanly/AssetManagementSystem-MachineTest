using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Repositories
{
    public class LoginRepositoryImpl : ILoginRepository
    {
        private readonly AssetManagementDbContext _context;

        public LoginRepositoryImpl(AssetManagementDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<Login>> InsertUser(Login login)
        {
            try
            {
                if(_context != null)
                {
                    await _context.Logins.AddAsync(login);
                    await _context.SaveChangesAsync();
                    return login;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return null;
        }

        public async Task<ActionResult<Login>> ValidateUser(string username, string password)
        {
            if (_context != null)
            {
                Login? dbUser = _context.Logins.FirstOrDefault(
                   u => u.Username == username && u.Password == password);

                if (dbUser != null)
                {
                    return dbUser;
                }
            }

            return null;
        }
    }
}
