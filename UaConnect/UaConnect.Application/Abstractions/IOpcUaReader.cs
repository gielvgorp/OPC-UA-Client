using System;
using System.Collections.Generic;
using System.Text;
using UaConnect.Application.Common.Models;

namespace UaConnect.Application.Abstractions
{
    public interface IOpcUaReader
    {
        Task<OpcUaValue> ReadAsync(string nodeId, CancellationToken cancellationToken = default);
    }
}
