using AssetManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementSystem.Repositories
{
    public class AssetRepositoryImpl : IAssetRepository
    {
        // Field
        private readonly AssetManagementDbContext _context;

        // DI
        public AssetRepositoryImpl(AssetManagementDbContext context)
        {
            _context = context;
        }

        // Display all assets
        public async Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAsset()
        {
            if (_context != null)
            {
                return await _context.AssetMasters.ToListAsync();
            }
            return null;
        }

        // Display one asset by id
        public async Task<ActionResult<AssetMaster>> GetAssetById(int id)
        {
            if (_context != null)
            {
                return await _context.AssetMasters.FindAsync(id);
            }
            return null;
        }

        // Add a new asset
        public async Task<ActionResult<AssetMaster>> InsertAsset(AssetMaster asset)
        {
            try
            {
                if (_context != null)
                {
                    await _context.AssetMasters.AddAsync(asset);
                    await _context.SaveChangesAsync();
                    return asset;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return null;
        }

        // update asset by id
        public async Task<ActionResult<AssetMaster>> UpdateAsset(int id, AssetMaster asset)
        {
            if(id != asset.AmId)
            {
                throw new ArgumentException("Asset ID mismatch");
            }

            var existingAsset = _context.AssetMasters.Find(id);

            if (existingAsset == null)
            {
                throw new KeyNotFoundException("Asset not found");
            }

            _context.Entry(existingAsset).CurrentValues.SetValues(asset);
            await _context.SaveChangesAsync();

            return asset;
        }

        // Delete asset by id
        public async Task DeleteAsset(int id)
        {
            var asset = await _context.AssetMasters.FindAsync(id);
            if (asset != null)
            {
                _context.AssetMasters.Remove(asset);
                await _context.SaveChangesAsync();
            }
        }
    }
}
