using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Repositories
{
    public interface IAssetRepository
    {
        // Adding Asset
        Task<ActionResult<AssetMaster>> InsertAsset(AssetMaster asset);

        // Display all Asset
        Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAsset();

        // Display one Asset by id
        Task<ActionResult<AssetMaster>> GetAssetById(int id);

        // Update Asset
        Task<ActionResult<AssetMaster>>UpdateAsset(int id,AssetMaster asset);

        // Delete Asset
        Task DeleteAsset(int id);
    }
}
