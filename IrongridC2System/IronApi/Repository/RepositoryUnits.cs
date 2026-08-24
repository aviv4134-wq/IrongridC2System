using Consumer;
using Consumer.Models;
using IronApi.DTO;
using Microsoft.EntityFrameworkCore;

namespace IronApi.Repository
{
    public class RepositoryUnits : IUnits
    {
        private IronGridApplication _context;

        public RepositoryUnits(IronGridApplication context)
        {
            _context = context;

        }

        public async Task<Unit?> GetUnitByIdAsync(int id)
        {
            var unit = await _context.Units.FirstOrDefaultAsync(a => a.Id == id);

            return unit;

        }

        public async Task CreateUnitAsync(PostUnitRequset newUnit)
        {
            if (string.IsNullOrEmpty(newUnit.Sector) || string.IsNullOrWhiteSpace(newUnit.Sector))
                newUnit.Sector = "General";

            if (string.IsNullOrEmpty(newUnit.UnitName) || string.IsNullOrWhiteSpace(newUnit.UnitName))
                newUnit.UnitName = "Unknown Unit";


            Unit addUnit  = new Unit
            {
                Id = newUnit.Id,
                Sector = newUnit.Sector,
                UnitName = newUnit.UnitName
            };
            
            await _context.Units.AddAsync(addUnit);

            await _context.SaveChangesAsync();
        }
    }
}
