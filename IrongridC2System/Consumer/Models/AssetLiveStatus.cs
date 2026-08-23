using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer
{
    public class AssetLiveStatus
    {
        public int AssetId { get; set; }

        public string AssetType { get; set; }

        public string RawValue { get; set; }

        public string ProcessedStatus { get; set; }

        public bool IsVerified { get; set; }

        
        public DateTime LastUpdate { get; set; }




    }
}
