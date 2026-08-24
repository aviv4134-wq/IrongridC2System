using Consumer.Models;
using IronApi.DTO;

namespace IronApi.Repository
{
    public interface IUnits
    {
        public  Task<Unit?> GetUnitByIdAsync(int id);
        public Task CreateUnitAsync(PostUnitRequset newUnit);
    }
}
