using Consumer.Models;
using System.ComponentModel.DataAnnotations;

namespace IronApi.DTO
{
    public class AssetUpdateRequset
    {
        public int UnitId { get; set; }

        [Required]
        public string AssetSerial { get; set; }

        
        public string Type { get; set; } = "GenericAsset";
    }
}
