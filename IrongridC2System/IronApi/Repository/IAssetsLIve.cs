using IronApi.DTO;

namespace IronApi.Repository
{
    public interface IAssetsLIve
    {
        public Task<IEnumerable<assetsAssetsLiveRespond>> GetAssetsWithLiveAssetsAsync(); 

        public Task<assetsAssetsLiveRespond?> GetAssetWithLiveAssetAsync(int id);

        public Task<IEnumerable<assetsAssetsLiveRespond>> GetAllAssetsBYStatusAsync(string status);

        public Task<IEnumerable<CriticlaAssetsResponse>> GetAllCriticlaAssetsAsync();

        public  Task<IEnumerable<AsstestsBYUnitResponse>>? GetAllAssetsByUnitAsync(int unitId);


        public Task<IEnumerable<SummaryByUnitResponse>> GetSummeryByUnitAsync();
    }
}
