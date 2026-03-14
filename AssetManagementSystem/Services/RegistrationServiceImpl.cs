using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public class RegistrationServiceImpl : IRegistrationService
    {
        private readonly IRegisterationRepository _repository;

        public RegistrationServiceImpl(IRegisterationRepository repository)
        {
            _repository = repository;
        }

        public async Task<ActionResult<UserRegistration>> CreateRegistration(UserRegistration user)
        {
            return await _repository.CreateRegistration(user);
        }

        

        public async Task<ActionResult<IEnumerable<UserRegistration>>> GetAllRegistrations()
        {
            return await _repository.GetAllRegistrations();
        }

        public async Task<ActionResult<UserRegistration>> GetRegistrationById(int id)
        {
            return await _repository.GetRegistrationById(id);
        }

        public async Task<ActionResult<UserRegistration>> UpdateRegistration(int id, UserRegistration user)
        {
            return await _repository.UpdateRegistration(id, user);
        }

        public async Task DeleteRegistration(int id)
        {
            await _repository.DeleteRegistration(id);
        }
    }
}
