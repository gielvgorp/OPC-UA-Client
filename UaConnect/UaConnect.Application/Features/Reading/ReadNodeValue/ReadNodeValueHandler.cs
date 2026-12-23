using UaConnect.Application.Abstractions;
using UaConnect.Application.Common.Models;

namespace UaConnect.Application.Features.Reading.ReadNodeValue
{
    public class ReadNodeValueHandler
    {
        private readonly IOpcUaReader _reader;

        public ReadNodeValueHandler(IOpcUaReader reader)
        {
            _reader = reader;
        }

        public async Task<OpcUaValue> HandleAsync(ReadNodeValueRequest request, CancellationToken cancellationToken = default)
        {
            return await _reader.ReadAsync(request.NodeId, cancellationToken);
        }
    }
}
