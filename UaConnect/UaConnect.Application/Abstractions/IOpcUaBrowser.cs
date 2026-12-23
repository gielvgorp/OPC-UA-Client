using UaConnect.Application.Common.Models;

namespace UaConnect.Application.Abstractions
{
    public interface IOpcUaBrowser
    {
        Task<IReadOnlyList<OpcUaNode>> BrowseAsync(string? nodeId, CancellationToken cancellationToken = default);
    }
}
