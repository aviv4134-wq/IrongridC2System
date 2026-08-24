namespace IronApi
{
    public class AsstestsBYUnitResponse
    {
        public int assetId { get; set; }

        public string AssetSerial { get; set; } = string.Empty;

        public string assetType { get; set; } = string.Empty;

        public string? ProcessedStatus { get; set; } = string.Empty;

        public bool? IsVerified { get; set; }

        public DateTime? LastUpdate { get; set; }
    }
}
