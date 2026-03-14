using AssetManagementSystem.Models;
using AssetManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public class AssetServiceImpl : IAssetService
    {
        private readonly IAssetRepository _repository;

        public AssetServiceImpl(IAssetRepository repository)
        {
            _repository = repository;
        }


        public async Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAsset()
        {
            return await _repository.GetAllAsset();
        }

        public async Task<ActionResult<AssetMaster>> GetAssetById(int id)
        {
            return await _repository.GetAssetById(id);
        }

        public async Task<ActionResult<AssetMaster>> InsertAsset(AssetMaster asset)
        {
            return await _repository.InsertAsset(asset);
        }

        public async Task<ActionResult<AssetMaster>> UpdateAsset(int id, AssetMaster asset)
        {
            return await _repository.UpdateAsset(id, asset);
        }

        public async Task DeleteAsset(int id)
        {
            await _repository.DeleteAsset(id);
        }
    }
}
