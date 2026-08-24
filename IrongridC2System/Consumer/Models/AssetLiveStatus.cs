using Consumer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer
{
    public class AssetLiveStatus
    {
        [Key]
        public int AssetId { get; set; }

        public Asset asset { get; set; }

        [AllowedValues("UAV" , "PerimeterSensor")]
        public string AssetType { get; set; }

        [Required]
        public string RawValue { get; set; }

        public string ProcessedStatus { get; set; }

        [Required]
        public bool IsVerified { get; set; }

        [Required]
        
        public DateTime LastUpdate { get; set; }




    }
}
