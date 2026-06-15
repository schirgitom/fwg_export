using DAL.UnitOfWork;
using Serilog;
using Utilities.Logging;
using Utils;

namespace FWGCentral;

public class CentralClient : ICentralClient
{

    ILogger log = ExportLogger.Logger.ForContext<CentralClient>();
    private CentralAPISettings APISettings = null;
    private String BaseUrl;
    public CentralClient(ISettings settings)
    {
        APISettings = settings.CentralApiSettings;

        if (APISettings != null)
        {

            BaseUrl = APISettings.Host + ":" + APISettings.Port;
        }
    }

    public async Task<List<Region>> GetRegions()
    {
        log.Debug("Start Getting Regions");

        using (var httpclient = new HTTPClient(APISettings))
        {
            RegionClient regionClient = new RegionClient(BaseUrl, httpclient.Client);

            try
            {
                return await regionClient.AllAsync();
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Regions");
                return null;
            }
        }

        return null;
    }

    public async Task<List<Customer>> GetCustomersForHeidi()
    {
        log.Debug("Start Getting Customers for Heidi");

        using (var httpclient = new HTTPClient(APISettings))
        {
            CustomerClient customerClient = new CustomerClient(BaseUrl, httpclient.Client);

            try
            {
                return await customerClient.GetCustomersForHeidiAsync();
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Customers for Heidi");
                return null;
            }
        }

        return null;
    }

    public async Task<List<HeatDevice>> GetHeatDevicesForCustomer(int CustomerID)
    {
        log.Debug("Start Getting Heat Devices for Customer");

        using (var httpclient = new HTTPClient(APISettings))
        {
            HeatDeviceClient heatDeviceClient = new HeatDeviceClient(BaseUrl, httpclient.Client);

            try
            {
                return await heatDeviceClient.GetForCustomerAsync(CustomerID);
            }
            catch (Exception e)
            {
                log.Error(e, "Could not get Heat Devices for Customer");
                return null;
            }
        }

        return null;
    }
}
