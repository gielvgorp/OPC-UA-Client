using UaConnect.Application.Abstractions;
using UaConnect.Application.Common.Models;

namespace UaConnect.Application.Features.Browsing.BrowseNodes
{
    public class BrowseNodesHandler
    {
        private readonly IOpcUaBrowser _browser;

        public BrowseNodesHandler(IOpcUaBrowser browser)
        {
            _browser = browser;
        }

        public async Task<IReadOnlyList<OpcUaNode>> HandleAsync(BrowseNodesRequest request, CancellationToken cancellationToken = default)
        {
            return await _browser.BrowseAsync(request.NodeId, cancellationToken);
        }
    }
}
