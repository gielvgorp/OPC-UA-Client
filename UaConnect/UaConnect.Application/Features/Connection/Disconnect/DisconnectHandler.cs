using UaConnect.Application.Abstractions;

namespace UaConnect.Application.Features.Connection.Disconnect
{
    public class DisconnectHandler
    {
        private readonly IOpcUaConnection _connection;

        public DisconnectHandler(IOpcUaConnection connection)
        {
            _connection = connection;
        }

        public async Task HandleAsync(CancellationToken cancellationToken = default)
        {
            await _connection.DisconnectAsync(cancellationToken);
        }
    }
}
