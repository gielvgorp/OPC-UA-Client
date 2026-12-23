using UaConnect.Application.Common.Models;

namespace UaConnect.Application.Abstractions
{
    public interface IOpcUaConnection
    {
        ConnectionStatus Status { get; }

        Task ConnectAsync(string endpoint, CancellationToken cancellationToken = default);

        Task DisconnectAsync(CancellationToken cancellationToken = default);
    }
}
