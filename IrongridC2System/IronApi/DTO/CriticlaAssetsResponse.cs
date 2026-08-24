namespace IronApi.DTO
{
    public class CriticlaAssetsResponse
    {
        public int assetId { get; set; }

        public string AssetSerial { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string unitName { get; set; } = string.Empty;

        public string sector { get; set; } = string.Empty;


        public string? ProcessedStatus { get; set; } = string.Empty;

        public bool? IsVerified { get; set; }

        public DateTime? LastUpdate { get; set; }
    }
}
