namespace UaConnect.Application.Common.Models
{
    public class OpcUaNode
    {
        public string NodeId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string BrowseName { get; set; } = string.Empty;
        public string NodeClass { get; set; } = string.Empty;
    }
}
