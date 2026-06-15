using DAL.UnitOfWork;
using Newtonsoft.Json;
using System.ComponentModel;

namespace Utils.Consul
{
    public class ConsulSettingsHandler : ISettingsHandler
    {
        ISettings Settings { get; set; }
        public ConsulSettingsHandler(ISettings settings)
        {
            Settings = settings;
        }
        public async Task Load()
        {
            using (ConsulClient cli = new ConsulClient())
            {
                Boolean conn = await cli.Connect();

                if (conn)
                {
                    try
                    {
                        String logger = await cli.GetKey("Export/Logger");
                        Settings.LoggerSettings = logger;

                        String centralapi = await cli.GetKey("Export/CentralAPI");
                        CentralAPISettings centralAPISettings = JsonConvert.DeserializeObject<CentralAPISettings>(centralapi);
                        Settings.CentralApiSettings = centralAPISettings;

                        String persistenceAPI = await cli.GetKey("Export/PersistenceAPI");
                        PersistenceAPISettings persistenceAPISettings = JsonConvert.DeserializeObject<PersistenceAPISettings>(persistenceAPI);
                        Settings.PersistenceApiSettings = persistenceAPISettings;
                    }
                    catch (Exception ex)
                    {
                        WarningException myEx = new WarningException("Error during reading configuration", ex);
                        Console.WriteLine(myEx);
                    }

                }

            }
        }
    }
}
