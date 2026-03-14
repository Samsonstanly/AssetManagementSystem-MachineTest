using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Repositories
{
    public interface ILoginRepository
    {
        Task<ActionResult<Login>>InsertUser(Login login);
        Task<ActionResult<Login>> ValidateUser(string username,string password);
    }
}
