using Consumer.Models;
using IronApi.DTO;
using IronApi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace IronApi.Controllers;


[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase

{
    private readonly IAssets _repo;

    public AssetsController(IAssets repo)
    {
        _repo = repo;
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<Asset>> GetAssetById(int id)
    {
        var asset = await _repo.GetAssetByIdAsync(id);

        if (asset == null) return NotFound();

        return Ok(asset);

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> GetAssetById(int id,AssetUpdateRequset updateAsset)
    {
       var isUpdated  = await _repo.UpdateAssetAsync(id, updateAsset);

        if (isUpdated == false) return NotFound();

        return NoContent();
    }


}
