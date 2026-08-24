using IronApi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace IronApi.Controllers;


[ApiController]
[Route("api/assets-status")]
public class AssetsStatusController : ControllerBase
{
    private IAssetsLIve _repo;

    public AssetsStatusController(IAssetsLIve repo)
    {
        _repo = repo;
    }

    [HttpGet("status")]
    public async Task<ActionResult<IEnumerable<assetsAssetsLiveRespond>>> GetAllAssetsBYStatus([FromQuery] string status)
    {
        var resoult = await _repo.GetAllAssetsBYStatusAsync(status);
        return Ok(resoult);
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<assetsAssetsLiveRespond>>> GetAssetsWithLiveAssets()
    {
        var resoult = await _repo.GetAssetsWithLiveAssetsAsync();

        return Ok(resoult);

    }


    [HttpGet("{id}")]
    public async Task<ActionResult<assetsAssetsLiveRespond>> GetAssetDetails(int id)
    {
      
        var resoult = await _repo.GetAssetWithLiveAssetAsync(id);

        if (resoult == null) return NotFound();

        return Ok(resoult);
                
    }

    

}
