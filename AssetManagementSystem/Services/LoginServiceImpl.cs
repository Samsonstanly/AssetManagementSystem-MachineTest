using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public class LoginServiceImpl : ILoginService
    {
        private readonly ILoginRepository _loginRepository;

        public LoginServiceImpl(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        public async Task<ActionResult<Login>> RegisterUser(Login login)
        {
            return await _loginRepository.InsertUser(login);    
        }

        public async Task<ActionResult<Login>> ValidateUser(string username, string password)
        {
            return await _loginRepository.ValidateUser(username, password);
        }
    }
}
