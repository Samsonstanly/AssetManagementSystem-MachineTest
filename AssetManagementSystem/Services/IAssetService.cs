using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Services
{
    public interface IAssetService
    {
        Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAsset();

        Task<ActionResult<AssetMaster>> GetAssetById(int id);

        Task<ActionResult<AssetMaster>> InsertAsset(AssetMaster asset);

        Task<ActionResult<AssetMaster>> UpdateAsset(int id, AssetMaster asset);

        Task DeleteAsset(int id);
    }
}
