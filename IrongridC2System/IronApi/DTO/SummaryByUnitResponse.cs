namespace IronApi
{
    public class SummaryByUnitResponse
    {
        public int Id { get; set; }


        public string UnitName { get; set; }


        public string Sector { get; set; }

        public int totalAssets { get; set; }

        public int stableAssets { get; set; }

        public int warningAssets { get; set; }

        public int unverifiedAssets { get; set; }
    }
}
