using UaConnect.Application.Common.Models;
using UaConnect.Application.Features.Connection.Connect;
using UaConnect.Application.Abstractions;
using UaConnect.Application.Features.Connection.Disconnect;
using UaConnect.Application.Features.Browsing.BrowseNodes;
using UaConnect.Application.Features.Reading.ReadNodeValue;

namespace UaConnect
{
    public partial class MainForm : Form
    {
        private readonly ConnectHandler _connectHandler;
        private readonly IOpcUaConnection _connection;
        private readonly DisconnectHandler _disconnectHandler;
        private readonly BrowseNodesHandler _browseNodesHandler;
        private readonly ReadNodeValueHandler _readNodeValueHandler;

        public MainForm(ConnectHandler connectHandler, IOpcUaConnection connection, DisconnectHandler disconnectHandler, ReadNodeValueHandler readNodeValueHandler, BrowseNodesHandler browseNodesHandler)
        {
            InitializeComponent();

            _connectHandler = connectHandler;
            _connection = connection;
            _disconnectHandler = disconnectHandler;
            _browseNodesHandler = browseNodesHandler;
            _readNodeValueHandler = readNodeValueHandler;

            btnReadValue.Enabled = false;

            UpdateConnectionStatus(ConnectionStatus.Disconnected);
        }

        private async Task LoadAddressSpaceAsync()
        {
            tvAddressSpace.Nodes.Clear();

            var nodes = await _browseNodesHandler.HandleAsync(new BrowseNodesRequest(null));

            foreach (var node in nodes)
            {
                tvAddressSpace.Nodes.Add(CreateTreeNode(node));
            }

            AddLog("Address space loaded successfully.");
        }

        private TreeNode CreateTreeNode(OpcUaNode node)
        {
            var treeNode = new TreeNode(node.DisplayName)
            {
                Tag = node
            };

            treeNode.Nodes.Add(new TreeNode("Loading..."));

            return treeNode;
        }

        private void UpdateConnectionStatus(ConnectionStatus status)
        {
            lblConnectionStatus.Text = status.ToString();
            tslConnectionStatus.Text = status.ToString();

            Color statusColor;

            switch (status)
            {
                case ConnectionStatus.Connected:
                    statusColor = Color.Green;
                    break;

                case ConnectionStatus.Connecting:
                case ConnectionStatus.Disconnecting:
                    statusColor = Color.Orange;
                    break;

                default:
                    statusColor = Color.Red;
                    break;
            }

            lblConnectionStatus.ForeColor = statusColor;
            tslConnectionStatus.ForeColor = statusColor;

            btnConnect.Enabled =
                status == ConnectionStatus.Disconnected ||
                status == ConnectionStatus.Faulted;

            btnDisconnect.Enabled = status == ConnectionStatus.Connected;

            lblEndpoint.Enabled = btnConnect.Enabled;

            tvAddressSpace.Enabled = status == ConnectionStatus.Connected;
            
            btnReadValue.Enabled =
                status == ConnectionStatus.Connected &&
                tvAddressSpace.SelectedNode?.Tag is OpcUaNode node &&
                node.NodeClass == "Variable";

        }

        private void AddLog(string message, string level = "INFO")
        {
            rtbActivityLog.AppendText($"[{DateTime.Now:HH:mm:ss}] [{level}] {message}" + Environment.NewLine);

            rtbActivityLog.SelectionStart = rtbActivityLog.TextLength;
            rtbActivityLog.ScrollToCaret();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string endpoint = txbEndpoint.Text.Trim();

            UpdateConnectionStatus(ConnectionStatus.Connecting);

            AddLog($"Connecting to {endpoint}...");

            try
            {
                var request = new ConnectRequest(endpoint);

                var result = await _connectHandler.HandleAsync(request);

                if (result.Success)
                {
                    AddLog(result.Message);

                    await LoadAddressSpaceAsync();
                }
                else
                {
                    AddLog(result.Message, "WARNING");
                }
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
            }
            finally
            {
                UpdateConnectionStatus(_connection.Status);
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            rtbActivityLog.Clear();
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            UpdateConnectionStatus(ConnectionStatus.Disconnecting);

            AddLog("Disconnecting from OPC UA server...");

            try
            {
                await _disconnectHandler.HandleAsync();

                tvAddressSpace.Nodes.Clear();
                pgNodeDetails.SelectedObject = null;
                dgvMonitoredItems.Rows.Clear();

                AddLog("Successfully disconnected from OPC UA server.");
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
            }
            finally
            {
                UpdateConnectionStatus(_connection.Status);
            }
        }

        private async void tvAddressSpace_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var treeNode = e.Node;

            if (treeNode == null)
            {
                return;
            }

            if (treeNode.Tag is not OpcUaNode opcUaNode)
            {
                return;
            }

            if (treeNode.Nodes.Count != 1 ||
                treeNode.Nodes[0].Text != "Loading...")
            {
                return;
            }

            try
            {
                treeNode.Nodes.Clear();

                var nodes = await _browseNodesHandler.HandleAsync(
                    new BrowseNodesRequest(opcUaNode.NodeId));

                foreach (var node in nodes)
                {
                    treeNode.Nodes.Add(CreateTreeNode(node));
                }
            }
            catch (Exception ex)
            {
                treeNode.Nodes.Clear();
                treeNode.Nodes.Add(new TreeNode("Loading..."));

                AddLog(ex.Message, "ERROR");
            }
        }

        private void tvAddressSpace_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is OpcUaNode node)
            {
                pgNodeDetails.SelectedObject = node;

                btnReadValue.Enabled = node.NodeClass == "Variable";
            }
            else
            {
                pgNodeDetails.SelectedObject = null;

                btnReadValue.Enabled = false;
            }
        }

        private async void btnReadValue_Click(object sender, EventArgs e)
        {
            if (tvAddressSpace.SelectedNode?.Tag is not OpcUaNode node)
            {
                return;
            }

            btnReadValue.Enabled = false;

            try
            {
                var result = await _readNodeValueHandler.HandleAsync(new ReadNodeValueRequest(node.NodeId));

                pgNodeDetails.SelectedObject = new
                {
                    node.NodeId,
                    node.DisplayName,
                    node.BrowseName,
                    node.NodeClass,
                    result.Value,
                    result.StatusCode,
                    result.SourceTimestamp,
                    result.ServerTimestamp
                };

                AddLog(string.Format("Read {0}: {1} ({2})", node.DisplayName, result.Value, result.StatusCode));
            }
            catch (Exception ex)
            {
                AddLog(ex.Message, "ERROR");
            }
            finally
            {
                btnReadValue.Enabled =
                    _connection.Status == ConnectionStatus.Connected &&
                    tvAddressSpace.SelectedNode?.Tag is OpcUaNode selected &&
                    selected.NodeClass == "Variable";
            }
        }
    }
}
