using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        // FIELD
        private readonly IAssetService _assetService;

        // DI
        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        // CREATE ASSET
        [HttpPost]
        [Authorize(AuthenticationSchemes = "Bearer")]

        public async Task<ActionResult<AssetMaster>> InsertAsset(AssetMaster asset)
        {
            var result = await _assetService.InsertAsset(asset);

            if (result == null)
            {
                return BadRequest("Asset creation failed");
            }

            return Ok(result);
        }

        // GET ALL ASSETS
        [HttpGet]
        [Authorize(AuthenticationSchemes = "Bearer")]

        public async Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAsset()
        {
            var assets = await _assetService.GetAllAsset();

            if (assets == null)
            {
                return NotFound();
            }

            return Ok(assets);
        }

        // GET ASSET BY ID
        [HttpGet("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer")]

        public async Task<ActionResult<AssetMaster>> GetAssetById(int id)
        {
            var asset = await _assetService.GetAssetById(id);

            if (asset == null)
            {
                return NotFound("Asset not found");
            }

            return Ok(asset);
        }

        // UPDATE ASSET
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer")]

        public async Task<ActionResult<AssetMaster>> UpdateAsset(int id, AssetMaster asset)
        {
            try
            {
                var updatedAsset = await _assetService.UpdateAsset(id, asset);
                return Ok(updatedAsset);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE ASSET
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer")]

        public async Task<IActionResult> DeleteAsset(int id)
        {
            await _assetService.DeleteAsset(id);
            return Ok("Asset deleted successfully");
        }
    }
}
