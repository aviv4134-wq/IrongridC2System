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




        public async Task<assetsAssetsLiveRespond?> GetAssetByIdAsync(int id)
        {
           var asset  = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);
            if (asset == null) return null;


            
           var result  = 
                new assetsAssetsLiveRespond
            {
                Id = asset.Id,
                AssetSerial = asset.AssetSerial,
                Type = asset.Type,
                UnitId = asset.UnitId,
                LastUpdate = asset.AssetLiveStatus?.LastUpdate,
                RawValue = asset.AssetLiveStatus?.RawValue,
                IsVerified = asset. AssetLiveStatus?.IsVerified,
                ProcessedStatus = asset.AssetLiveStatus?.ProcessedStatus
            };

            return result;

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

        public async Task<bool> DeleteByIdAsync(int id)
        {
            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);

            if (asset == null) return false;

             _context.Assets.Remove(asset);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
