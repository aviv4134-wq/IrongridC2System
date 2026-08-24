using Consumer.Models;
using IronApi.DTO;
using IronApi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace IronApi.Controllers;


[ApiController]
[Route("api/assets")]
public class AssetsController : ControllerBase

{
    private readonly IAssets _repoAssets;

    private readonly IUnits _repoUnits;

    public AssetsController(IAssets repoAssets,IUnits repoUnits)
    {
        _repoAssets = repoAssets;
        _repoUnits = repoUnits;
    }


    [HttpGet("{id}")]
    public async Task<ActionResult<assetsAssetsLiveRespond>> GetAssetById(string id)
    {
        try
        {
            int idResult = Int32.Parse(id);
            var asset = await _repoAssets.GetAssetByIdAsync(idResult);

            if (asset == null) return NotFound();

            return Ok(asset);
        }
        catch (FormatException)
        {
            return BadRequest();
        }

    }

    [HttpPut("{id}")]
    public async Task<IActionResult> GetAssetById(int id,AssetUpdateRequset updateAsset)
    {
       var isUpdated  = await _repoAssets.UpdateAssetAsync(id, updateAsset);

        if (isUpdated == false) return NotFound();

        return Ok();
    }

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteById(int id)
    {
        bool isDelted = await _repoAssets.DeleteByIdAsync(id);

        if (isDelted == false) return NotFound();

        return NoContent();
    }

    [HttpGet("units/{id}")]
    public async Task<ActionResult<Unit>> GetUnitById(int id)
    {
        var unit = await _repoUnits.GetUnitByIdAsync(id);

        if (unit == null) return NotFound();

        return Ok(unit);

    }



    [HttpPost("units")]
    public async Task<ActionResult> CreateUnit(PostUnitRequset newUnit)
    {
        await _repoUnits.CreateUnitAsync(newUnit);
        return CreatedAtAction(nameof(GetUnitById),new { id = newUnit.Id },null);
       
    }

    


}
