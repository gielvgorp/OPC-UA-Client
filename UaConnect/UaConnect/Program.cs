using Microsoft.Extensions.DependencyInjection;
using UaConnect.Application.Abstractions;
using UaConnect.Application.Features.Connection.Connect;
using UaConnect.Infrastructure.OpcUa;
using UaConnect.Application.Features.Connection.Disconnect;
using UaConnect.Application.Features.Browsing.BrowseNodes;
using UaConnect.Application.Features.Reading.ReadNodeValue;

namespace UaConnect
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            // Infrastructure
            services.AddSingleton<OpcUaSessionManager>();
            services.AddSingleton<IOpcUaConnection, OpcUaConnection>();
            services.AddTransient<ConnectHandler>();
            services.AddTransient<DisconnectHandler>();
            services.AddSingleton<IOpcUaBrowser, OpcUaBrowser>();
            services.AddTransient<BrowseNodesHandler>();
            services.AddSingleton<IOpcUaReader, OpcUaReader>();
            services.AddTransient<ReadNodeValueHandler>();

            // Application
            services.AddTransient<ConnectHandler>();

            // User Interface
            services.AddSingleton<MainForm>();

            using var serviceProvider = services.BuildServiceProvider();

            var mainForm = serviceProvider.GetRequiredService<MainForm>();

            System.Windows.Forms.Application.Run(mainForm);
        }
    }
}