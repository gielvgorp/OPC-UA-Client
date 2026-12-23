using Opc.Ua;
using Opc.Ua.Client;
using UaConnect.Application.Abstractions;
using UaConnect.Application.Common.Models;

namespace UaConnect.Infrastructure.OpcUa
{
    public class OpcUaBrowser : IOpcUaBrowser
    {
        private readonly OpcUaSessionManager _sessionManager;

        public OpcUaBrowser(OpcUaSessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task<IReadOnlyList<OpcUaNode>> BrowseAsync(string? nodeId, CancellationToken cancellationToken = default)
        {
            var session = _sessionManager.Session;

            if (session == null || !session.Connected)
            {
                throw new InvalidOperationException("No active OPC UA connection.");
            }

            var parentNodeId = string.IsNullOrWhiteSpace(nodeId) ? ObjectIds.ObjectsFolder : NodeId.Parse(nodeId);

            var browser = new Browser(session)
            {
                BrowseDirection = BrowseDirection.Forward,
                ReferenceTypeId = ReferenceTypeIds.HierarchicalReferences,
                IncludeSubtypes = true,
                NodeClassMask = 0
            };

            var references = await browser.BrowseAsync(parentNodeId, cancellationToken);

            var nodes = new List<OpcUaNode>();

            foreach (var reference in references)
            {
                var localNodeId = ExpandedNodeId.ToNodeId(reference.NodeId,  session.NamespaceUris);

                if (localNodeId == null)
                {
                    continue;
                }

                nodes.Add(new OpcUaNode
                {
                    NodeId = localNodeId.ToString(),
                    DisplayName = reference.DisplayName.Text,
                    BrowseName = reference.BrowseName.ToString(),
                    NodeClass = reference.NodeClass.ToString()
                });
            }

            return nodes;
        }
    }
}
