using Consumer.Models;
using IronApi.DTO;

namespace IronApi.Repository
{
    public interface IAssets
    {
        public Task<assetsAssetsLiveRespond?> GetAssetByIdAsync(int id);

        public Task<bool> UpdateAssetAsync(int id, AssetUpdateRequset updateAsset);

        public Task<bool> DeleteByIdAsync(int id);
        
    }
}
