using Microsoft.Extensions.Configuration;
using Serilog;
using System.Net;
using Utils;

namespace Utilities.Logging
{
    public class ExportLogger
    {
        ISettings Settings = null;
        Boolean IsInitialized = false;
        public ExportLogger(ISettings settings)
        {
            this.Settings = settings;
        }


        private static ILogger _Logger = null;

        public static ILogger Logger
        {
            get
            {
                return _Logger.EnrichContext();
            }
        }


        private async Task InitLogger()
        {

            if (!String.IsNullOrEmpty(Settings.LoggerSettings))
            {
                Serilog.Debugging.SelfLog.Enable(message =>
                {
                    Console.WriteLine(message);
                });


                var memoryConfig = new ConfigurationBuilder()
                    .AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(Settings.LoggerSettings)))
                    .Build();

                Log.Logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(memoryConfig)
                    .CreateLogger();

                _Logger = Log.Logger;
                _Logger.Information("Logger Initialized");
                IsInitialized = true;
            }
        }

        public async Task Init()
        {
            IsInitialized = false;
            await InitLogger();
        }
    }
}
