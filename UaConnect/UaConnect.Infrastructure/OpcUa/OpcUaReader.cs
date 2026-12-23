using Opc.Ua;
using Opc.Ua.Client;
using UaConnect.Application.Abstractions;
using UaConnect.Application.Common.Models;

namespace UaConnect.Infrastructure.OpcUa
{
    public class OpcUaReader : IOpcUaReader
    {
        private readonly OpcUaSessionManager _sessionManager;

        public OpcUaReader(OpcUaSessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task<OpcUaValue> ReadAsync(string nodeId, CancellationToken cancellationToken = default)
        {
            var session = _sessionManager.Session;

            if (session == null || !session.Connected)
            {
                throw new InvalidOperationException("No active OPC UA connection.");
            }

            var value = await session.ReadValueAsync(NodeId.Parse(nodeId), cancellationToken);

            return new OpcUaValue
            {
                NodeId = nodeId,
                Value = value.Value,
                StatusCode = value.StatusCode.ToString(),
                SourceTimestamp = (DateTime)value.SourceTimestamp,
                ServerTimestamp = (DateTime)value.ServerTimestamp
            };
        }
    }
}
