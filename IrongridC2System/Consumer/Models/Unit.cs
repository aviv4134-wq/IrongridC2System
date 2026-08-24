using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.Models
{
    public class Unit
    {
        [Key]
        [Required]
        public int Id { get; set; }


        public string UnitName { get; set; } = "Unknown Unit";


        public string Sector { get; set; } = "General";

        public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    }
}
