using System.Net;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;

namespace Utilities.Logging;

public static class LoggingEnrichment
{
    public static ILogger EnrichContext(this ILogger logger)
    {
        return logger.ForContext("Host", Dns.GetHostName()).ForContext("API", "ExportAPI");
    }


}
