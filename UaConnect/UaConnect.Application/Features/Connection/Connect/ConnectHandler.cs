using UaConnect.Application.Abstractions;

namespace UaConnect.Application.Features.Connection.Connect
{
    public class ConnectHandler
    {
        private readonly IOpcUaConnection _connection;

        public ConnectHandler(IOpcUaConnection connection)
        {
            _connection = connection;
        }

        public async Task<ConnectResult> HandleAsync(ConnectRequest request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Endpoint))
            {
                return new ConnectResult(false, "Please enter a server endpoint.");
            }

            if (!Uri.TryCreate(request.Endpoint, UriKind.Absolute, out var uri) || uri.Scheme != "opc.tcp" || string.IsNullOrWhiteSpace(uri.Host))
            {
                return new ConnectResult(false, "Invalid OPC UA endpoint.");
            }

            await _connection.ConnectAsync(request.Endpoint, cancellationToken);

            return new ConnectResult(true, "Successfully connected to the OPC UA server.");
        }
    }
}
