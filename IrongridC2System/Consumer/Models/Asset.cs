using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Models
{
    public class Asset
    {
        [Key]
        [Required]
        public int AssetId { get; set; }

        public int UnitId { get; set; }

        public Unit unit { get; set; }

        [Required]
        public string AssetSerial { get; set; }

        public string AssetType { get; set; } = "GenericAsset";

        public AssetLiveStatus AssetLiveStatus { get; set; }
    }
}
