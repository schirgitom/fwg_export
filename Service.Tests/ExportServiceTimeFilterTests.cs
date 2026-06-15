using FWGCentral;
using FWGDataPersistence;
using OfficeOpenXml;
using Serilog;
using Service;
using System.Reflection;
using Xunit;

namespace Service.Tests;

public class ExportServiceTimeFilterTests
{
    public ExportServiceTimeFilterTests()
    {
        ILogger testLogger = new LoggerConfiguration().CreateLogger();
        FieldInfo? loggerField = typeof(Utilities.Logging.ExportLogger).GetField(
            "_Logger",
            BindingFlags.NonPublic | BindingFlags.Static
        );

        loggerField?.SetValue(null, testLogger);
    }

    [Fact]
    public async Task ExportForDay_FiltersMeasurementsToRequestedLocalDateOnly()
    {
        // EPPlus requires a license context for package creation/loading.
        ExcelPackage.License.SetNonCommercialPersonal("Test");

        DateTime requestedDate = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Unspecified);

        Region region = CreateRegion(100);
        Customer customer = CreateCustomer(1, "723");

        List<HeatDevice> devices =
        [
            CreateDevice("SERIAL-IN-START", "db-start", region.Id, customer.Id),
            CreateDevice("SERIAL-IN-END", "db-end", region.Id, customer.Id),
            CreateDevice("SERIAL-OUT-PREV", "db-prev", region.Id, customer.Id),
            CreateDevice("SERIAL-OUT-NEXT", "db-next", region.Id, customer.Id)
        ];

        Dictionary<string, HeatMeasurement> measurements = new()
        {
            ["db-start"] = new HeatMeasurement
            {
                CreationDate = CreateLocalDateTimeOffset(2026, 6, 10, 0, 0, 0),
                Energy = 1000,
                Volume = 10
            },
            ["db-end"] = new HeatMeasurement
            {
                CreationDate = CreateLocalDateTimeOffset(2026, 6, 10, 23, 59, 59),
                Energy = 2000,
                Volume = 20
            },
            ["db-prev"] = new HeatMeasurement
            {
                CreationDate = CreateLocalDateTimeOffset(2026, 6, 9, 23, 59, 59),
                Energy = 3000,
                Volume = 30
            },
            ["db-next"] = new HeatMeasurement
            {
                CreationDate = CreateLocalDateTimeOffset(2026, 6, 11, 2, 0, 0),
                Energy = 4000,
                Volume = 40
            }
        };

        FakeCentralClient central = new([region], [customer], new() { [customer.Id] = devices });
        FakePersistenceClient persistence = new(measurements);
        ExportService sut = new(central, persistence);

        byte[] result = await sut.ExportForDay(requestedDate);

        Assert.NotNull(result);
        Assert.NotEmpty(result);

        using ExcelPackage package = new(new MemoryStream(result));
        ExcelWorksheet worksheet = package.Workbook.Worksheets["Export"];

        Assert.NotNull(worksheet);
        Assert.NotNull(worksheet.Dimension);
        Assert.Equal(3, worksheet.Dimension.End.Row); // Header + 2 in-range rows.

        DateTime firstExportTime = worksheet.Cells[2, 3].GetValue<DateTime>();
        DateTime secondExportTime = worksheet.Cells[3, 3].GetValue<DateTime>();

        Assert.Equal(requestedDate.Date, firstExportTime.Date);
        Assert.Equal(requestedDate.Date, secondExportTime.Date);
        Assert.True(
            firstExportTime.TimeOfDay == new TimeSpan(0, 0, 0)
            || firstExportTime.TimeOfDay == new TimeSpan(23, 59, 59)
        );
        Assert.True(
            secondExportTime.TimeOfDay == new TimeSpan(0, 0, 0)
            || secondExportTime.TimeOfDay == new TimeSpan(23, 59, 59)
        );

        Assert.Equal(4, persistence.RequestedDates.Count);
        Assert.All(persistence.RequestedDates, calledDate => Assert.Equal(requestedDate.Date, calledDate.Date));
        Assert.All(persistence.RequestedDates, calledDate => Assert.Equal(TimeSpan.Zero, calledDate.TimeOfDay));
    }

    private static DateTimeOffset CreateLocalDateTimeOffset(int year, int month, int day, int hour, int minute, int second)
    {
        DateTime local = new(year, month, day, hour, minute, second, DateTimeKind.Unspecified);
        TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(local);
        return new DateTimeOffset(local, offset);
    }

    private static Region CreateRegion(int id)
    {
        return new Region
        {
            Id = id,
            RegionName = "R1",
            Host = "localhost",
            Port = 5432,
            Username = "user",
            Password = "pw"
        };
    }

    private static Customer CreateCustomer(int id, string customerNumber)
    {
        return new Customer
        {
            Id = id,
            CustomerNumber = customerNumber,
            Name = "Customer",
            SendToHeidi = true
        };
    }

    private static HeatDevice CreateDevice(string deviceId, string databaseName, int regionId, int customerId)
    {
        return new HeatDevice
        {
            DeviceID = deviceId,
            Topic = "topic",
            DeviceVendor = "vendor",
            FK_Region = regionId,
            FK_Customer = customerId,
            Active = true,
            DeviceName = "Device",
            DatabaseName = databaseName
        };
    }

    private sealed class FakeCentralClient : ICentralClient
    {
        private readonly List<Region> _regions;
        private readonly List<Customer> _customers;
        private readonly Dictionary<int, List<HeatDevice>> _devicesByCustomer;

        public FakeCentralClient(
            List<Region> regions,
            List<Customer> customers,
            Dictionary<int, List<HeatDevice>> devicesByCustomer)
        {
            _regions = regions;
            _customers = customers;
            _devicesByCustomer = devicesByCustomer;
        }

        public Task<List<Region>> GetRegions() => Task.FromResult(_regions);

        public Task<List<Customer>> GetCustomersForHeidi() => Task.FromResult(_customers);

        public Task<List<HeatDevice>> GetHeatDevicesForCustomer(int customerID)
        {
            _devicesByCustomer.TryGetValue(customerID, out List<HeatDevice>? devices);
            return Task.FromResult(devices ?? []);
        }
    }

    private sealed class FakePersistenceClient : IPersistenceClient
    {
        private readonly Dictionary<string, HeatMeasurement> _measurementsByDatabase;

        public FakePersistenceClient(Dictionary<string, HeatMeasurement> measurementsByDatabase)
        {
            _measurementsByDatabase = measurementsByDatabase;
        }

        public List<DateTime> RequestedDates { get; } = [];

        public Task<HeatMeasurement> GetMeasurementForDay(Region line, string database, DateTime date)
        {
            RequestedDates.Add(date);
            _measurementsByDatabase.TryGetValue(database, out HeatMeasurement? measurement);
            return Task.FromResult(measurement!);
        }
    }
}





