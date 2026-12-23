using Opc.Ua;
using Opc.Ua.Client;

namespace UaConnect.Infrastructure.OpcUa
{
    public class OpcUaSessionManager
    {
        private ISession? _session;

        public ISession? Session
        {
            get
            {
                return _session;
            }
        }

        public bool IsConnected
        {
            get
            {
                return _session?.Connected == true;
            }
        }

        public async Task ConnectAsync(ApplicationConfiguration configuration, ConfiguredEndpoint endpoint, CancellationToken cancellationToken = default)
        {
            if (_session != null)
            {
                throw new InvalidOperationException("A session already exists.");
            }

            _session = await DefaultSessionFactory.Instance.CreateAsync(
                configuration,
                endpoint,
                false,
                "UaConnect",
                60000,
                new UserIdentity(),
                default,
                cancellationToken);
        }

        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            if (_session == null)
            {
                return;
            }

            try
            {
                await _session.CloseAsync(cancellationToken);
            }
            finally
            {
                _session.Dispose();
                _session = null;
            }
        }
    }
}
