using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public interface ILoginService
    {
        Task<ActionResult<Login>> RegisterUser(Login login);
        Task<ActionResult<Login>> ValidateUser(string username, string password);
    }
}
