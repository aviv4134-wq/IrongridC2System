using Consumer;
using Consumer.Models;
using IronApi.DTO;
using Microsoft.EntityFrameworkCore;

namespace IronApi.Repository
{
    public class RepositoryLiveAssets : IAssetsLIve
    {
        private IronGridApplication _context;

        public RepositoryLiveAssets(IronGridApplication context)
        {
            _context = context;
        }


        public async Task<IEnumerable<assetsAssetsLiveRespond>> GetAssetsWithLiveAssetsAsync()
        {
           

            var assets = _context.Assets.AsQueryable();

 
            var resoult =  assets.Select(a =>  
            
            
            new assetsAssetsLiveRespond
            {
                Id = a.Id,
                AssetSerial = a.AssetSerial,
                Type = a.Type,
                UnitId = a.UnitId,
                LastUpdate = a.AssetLiveStatus.LastUpdate,
                RawValue = a.AssetLiveStatus.RawValue,
                IsVerified = a.AssetLiveStatus.IsVerified,
                ProcessedStatus = a.AssetLiveStatus.ProcessedStatus
            });

       

            return resoult;

        }

        public async Task<assetsAssetsLiveRespond?> GetAssetWithLiveAssetAsync(int id)
        {
            var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == id);

            if (asset == null) return null;

            var assetResoult = new assetsAssetsLiveRespond
            {
                Id = asset.Id,
                AssetSerial = asset.AssetSerial,
                Type = asset.Type,
                UnitId = asset.UnitId,
                LastUpdate = asset.AssetLiveStatus?.LastUpdate ,
                RawValue = asset.AssetLiveStatus?.RawValue,
                IsVerified = asset.AssetLiveStatus?.IsVerified,
                ProcessedStatus = asset.AssetLiveStatus?.ProcessedStatus
            };

            return assetResoult;


        }

        public async Task<IEnumerable<assetsAssetsLiveRespond>> GetAllAssetsBYStatusAsync(string status)
        {

            var resoult = _context.Assetlivestatuses.Where(a => a.ProcessedStatus == status).
                Select(a => new assetsAssetsLiveRespond
                {
                    Id = a.AssetId,
                    AssetSerial = a.asset.AssetSerial,
                    Type = a.asset.Type,
                    UnitId = a.asset.UnitId,
                    LastUpdate = a.LastUpdate,
                    RawValue = a.RawValue,
                    IsVerified = a.IsVerified,
                    ProcessedStatus = a.ProcessedStatus
                });

            return await resoult.ToListAsync();

        }


        public async Task<IEnumerable<CriticlaAssetsResponse>> GetAllCriticlaAssetsAsync()
        {
            var resoult = _context.Assetlivestatuses.Where(a => a.IsVerified == false || a.ProcessedStatus == "Warning")
                .Select(a => new CriticlaAssetsResponse
                {
                    assetId = a.AssetId,
                    AssetSerial = a.asset.AssetSerial,
                    Type = a.asset.Type,
                    unitName = a.asset.unit.UnitName,
                    LastUpdate = a.LastUpdate,
                    sector = a.asset.unit.Sector,
                
                    IsVerified = a.IsVerified,
                    ProcessedStatus = a.ProcessedStatus

                });

            return await resoult.ToListAsync();
        }

        public async Task<IEnumerable<AsstestsBYUnitResponse>>? GetAllAssetsByUnitAsync(int unitId)
        {
           var unit  = await _context.Units.FirstOrDefaultAsync(u=> u.Id == unitId);

            if (unit == null) return null;

            

          var resoult  = _context.Assets.Where(a => a.unit.Id == unitId)
                .Select (a =>
            new AsstestsBYUnitResponse
            {
                assetId = a.Id,
                AssetSerial = a.AssetSerial,
                ProcessedStatus = a.AssetLiveStatus.ProcessedStatus,
                IsVerified = a.AssetLiveStatus.IsVerified,
                assetType = a.Type,
                LastUpdate = a.AssetLiveStatus.LastUpdate
              
            });

            return await resoult.ToListAsync();


        }

        public async Task<IEnumerable<SummaryByUnitResponse>> GetSummeryByUnitAsync()
        {
            var resoult = _context.Units.Select(u => new SummaryByUnitResponse
            {
                Id = u.Id,
                UnitName = u.UnitName,
                Sector = u.Sector,
                totalAssets = u.Assets.Count(),
                stableAssets = u.Assets.Count(a => a.AssetLiveStatus.ProcessedStatus == "Stable"),
                warningAssets = u.Assets.Count(a => a.AssetLiveStatus.ProcessedStatus == "Warning"),
                unverifiedAssets = u.Assets.Count(a => a.AssetLiveStatus.IsVerified == false)

            });

            return await resoult.ToListAsync();

        }

    }
}

