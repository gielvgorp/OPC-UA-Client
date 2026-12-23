using Opc.Ua;
using Opc.Ua.Client;
using UaConnect.Application.Abstractions;
using UaConnect.Application.Common.Models;

namespace UaConnect.Infrastructure.OpcUa
{
    public class OpcUaConnection : IOpcUaConnection
    {
        private readonly OpcUaSessionManager _sessionManager;
        private readonly ITelemetryContext _telemetry;

        private ApplicationConfiguration? _configuration;

        public ConnectionStatus Status { get; private set; } = ConnectionStatus.Disconnected;

        public OpcUaConnection(OpcUaSessionManager sessionManager)
        {
            _sessionManager = sessionManager;
            _telemetry = DefaultTelemetry.Create(builder => { });
        }

        public async Task ConnectAsync(string endpoint, CancellationToken cancellationToken = default)
        {
            if (Status == ConnectionStatus.Connected || Status == ConnectionStatus.Connecting || Status == ConnectionStatus.Disconnecting)
            {
                throw new InvalidOperationException("A connection operation is already active.");
            }

            Status = ConnectionStatus.Connecting;

            try
            {
                if (_configuration == null)
                {
                    _configuration = await CreateConfigurationAsync();
                }

                var endpointDescription = await CoreClientUtils.SelectEndpointAsync(_configuration, endpoint, false, _telemetry, cancellationToken);

                if (endpointDescription == null)
                {
                    throw new InvalidOperationException("No suitable OPC UA endpoint found.");
                }

                var configuredEndpoint = new ConfiguredEndpoint(null, endpointDescription, EndpointConfiguration.Create(_configuration));

                await _sessionManager.ConnectAsync(_configuration, configuredEndpoint, cancellationToken);

                Status = ConnectionStatus.Connected;
            }
            catch
            {
                Status = ConnectionStatus.Faulted;
                throw;
            }
        }

        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            Status = ConnectionStatus.Disconnecting;

            try
            {
                await _sessionManager.DisconnectAsync(cancellationToken);

                Status = ConnectionStatus.Disconnected;
            }
            catch
            {
                Status = ConnectionStatus.Faulted;
                throw;
            }
        }

        private async Task<ApplicationConfiguration> CreateConfigurationAsync()
        {
            var configuration = new ApplicationConfiguration(_telemetry)
            {
                ApplicationName = "UaConnect",
                ApplicationUri = $"urn:{Environment.MachineName}:UaConnect",
                ApplicationType = ApplicationType.Client,

                SecurityConfiguration = new SecurityConfiguration
                {
                    ApplicationCertificate = new CertificateIdentifier
                    {
                        StoreType = "Directory",
                        StorePath = "%LocalApplicationData%/UaConnect/pki/own",
                        SubjectName = "CN=UaConnect"
                    },

                    TrustedIssuerCertificates = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "%LocalApplicationData%/UaConnect/pki/issuer"
                    },

                    TrustedPeerCertificates = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "%LocalApplicationData%/UaConnect/pki/trusted"
                    },

                    RejectedCertificateStore = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "%LocalApplicationData%/UaConnect/pki/rejected"
                    },

                    AutoAcceptUntrustedCertificates = false
                },

                TransportQuotas = new TransportQuotas
                {
                    OperationTimeout = 15000
                },

                ClientConfiguration = new ClientConfiguration
                {
                    DefaultSessionTimeout = 60000
                }
            };

            await configuration.ValidateAsync(ApplicationType.Client);

            return configuration;
        }
    }
}
