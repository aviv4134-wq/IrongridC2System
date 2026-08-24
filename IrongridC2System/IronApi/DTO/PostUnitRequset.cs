using System.ComponentModel.DataAnnotations;

namespace IronApi.DTO
{
    public class PostUnitRequset
    {
        
        [Required]
        public int Id { get; set; }


        public string UnitName { get; set; } = "Unknown Unit";


        public string Sector { get; set; } = "General";
    }
}
