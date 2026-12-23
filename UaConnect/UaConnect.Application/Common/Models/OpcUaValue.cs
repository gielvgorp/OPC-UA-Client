namespace UaConnect.Application.Common.Models
{
    public class OpcUaValue
    {
        public string NodeId { get; set; } = string.Empty;

        public object? Value { get; set; }

        public string StatusCode { get; set; } = string.Empty;

        public DateTime SourceTimestamp { get; set; }

        public DateTime ServerTimestamp { get; set; }
    }
}
