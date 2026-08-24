using IronApi.Repository;
using Microsoft.AspNetCore.Mvc;

namespace IronApi.Controllers;


[ApiController]
[Route("api/reports")]

public class OperationsReportsController : ControllerBase
{
    private IAssetsLIve _repo;

    public OperationsReportsController(IAssetsLIve repo)
    {
        _repo = repo;
    }


    [HttpGet("critical-assets")]
    public async Task<ActionResult<IEnumerable<assetsAssetsLiveRespond>>> GetAllCriticalassets()
    {
        var resoult = await _repo.GetAllCriticlaAssetsAsync();
        return Ok(resoult);
    }

    

    [HttpGet("unit/{unitId}/assets")]
    public async Task<ActionResult<IEnumerable<AsstestsBYUnitResponse>>> GetAllAssetsByUnit(int unitId )
    {
        

        var resoult = await _repo.GetAllAssetsByUnitAsync(unitId);

        if (resoult == null) return NotFound();

        return Ok(resoult);
    }

    [HttpGet("summary-by-unit")]
    public async Task<ActionResult<IEnumerable<SummaryByUnitResponse>>> GetSummeryByUnit()
    {
        var resoult = await _repo.GetSummeryByUnitAsync();

        return Ok(resoult);

    }
}
