using DAL.UnitOfWork;
using FWGDataPersistence;
using Serilog;
using Utilities.Logging;
using Utils;

namespace FWGCentral;

public class PersistenceClient : IPersistenceClient
{

    ILogger log = ExportLogger.Logger.ForContext<PersistenceClient>();
    private PersistenceAPISettings APISettings = null;
    private String BaseUrl;
    public PersistenceClient(ISettings settings)
    {
        APISettings = settings.PersistenceApiSettings;

        if (APISettings != null)
        {

            BaseUrl = APISettings.Host + ":" + APISettings.Port;
        }
    }


    public async Task<HeatMeasurement> GetMeasurementForDay(Region line, string database, DateTime date)
    {
        log.Debug("Start Getting Measurement for Day - Database {Database}", database);

        using (var httpclient = new PersistenceAPIHTTPClient(APISettings))
        {
            DateTime localDate = date.Kind switch
            {
                DateTimeKind.Utc => date.ToLocalTime().Date,
                DateTimeKind.Local => date.Date,
                _ => DateTime.SpecifyKind(date.Date, DateTimeKind.Local)
            };

            DateTimeOffset dto = new DateTimeOffset(localDate);
            MeasurementClient regionClient = new MeasurementClient(BaseUrl, httpclient.Client);

            try
            {
                return await regionClient.ForDayAsync(database, dto, line);
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Measurement for Day - Database {Database}", database);
                return null;
            }
        }

        return null;
    }
}
