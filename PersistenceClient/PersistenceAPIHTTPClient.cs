using DAL.UnitOfWork;
using Serilog;
using Utilities.Logging;
using Utils;

namespace FWGCentral;

public class PersistenceAPIHTTPClient : IDisposable
{
    public HttpClient Client { get; private set; }

    ILogger log = ExportLogger.Logger.ForContext<PersistenceAPIHTTPClient>();

    public PersistenceAPIHTTPClient(PersistenceAPISettings centralApiSettings)
    {
        Client = new HttpClient();

        String url = centralApiSettings.Host+":"+centralApiSettings.Port;

        log.Debug("Creating HTTP Client on {Url}", url);
        Client.BaseAddress = new Uri(url);

        int timeout = 3;

        if (centralApiSettings.Timeout > 0)
        {
            timeout = centralApiSettings.Timeout;
        }

        Client.Timeout = TimeSpan.FromSeconds(timeout);


    }


    public void Dispose()
    {
        log.Debug("Disposing HTTP client");
        if (Client != null)
        {
            Client.Dispose();
        }
    }
}
