using Consumer;
using Consumer.Models;
using IronApi.DTO;
using Microsoft.EntityFrameworkCore;
namespace IronApi.Repository
{
    public class RepositoryAssets : IAssets
    {
        private IronGridApplication _context;

        public RepositoryAssets(IronGridApplication context)
        {
            _context = context;
        }




        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
           var asset  = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);

           return asset;

        }

        public async Task<bool> UpdateAssetAsync(int id, AssetUpdateRequset updateAsset)
        {
            var asset =  await GetAssetByIdAsync(id);

            if (asset == null) return false;

           

            asset.AssetSerial = updateAsset.AssetSerial;

            asset.Type = updateAsset.Type;

            asset.UnitId = updateAsset.UnitId;

            if (string.IsNullOrEmpty(updateAsset.Type) || string.IsNullOrWhiteSpace(updateAsset.Type))
                asset.Type = "GenericAsset";





            await _context.SaveChangesAsync();
           
            return true;

        }
    }
}
