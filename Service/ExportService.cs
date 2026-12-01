using System.Reflection;
using FWGCentral;
using FWGDataPersistence;
using OfficeOpenXml;
using Serilog;
using Service.Export;
using Utilities.Logging;

namespace Service;

public class ExportService : IExportService
{
    private sealed class ExportMeasurementItem
    {
        public required string CustomerNumber { get; init; }
        public required string DeviceId { get; init; }
        public required DateTime MeasurementLocalDateTime { get; init; }
        public required HeatMeasurement Measurement { get; init; }
    }

    private sealed class IntervalExportMeasurementItem
    {
        public required string CustomerNumber { get; init; }
        public required string DeviceId { get; init; }
        public required IntervalMeasurementValue Measurement { get; init; }
    }

    private ICentralClient centralClient = null;
    private IPersistenceClient persistenceClient = null;

    public ExportService(ICentralClient centralClient, IPersistenceClient persistenceClient)
    {
        this.centralClient = centralClient;
        this.persistenceClient = persistenceClient;
    }

    private ILogger log = ExportLogger.Logger;

    public async Task<List<HeatDevice>> GetHeatDevicesForExport()
    {
        List<HeatDevice> allDevices = new List<HeatDevice>();

        try
        {
            List<Customer> customers = await centralClient.GetCustomersForHeidi();

            if (customers != null)
            {
                log.Debug("Customers ({Amount}) found - proceeding", customers.Count);

                foreach (Customer customer in customers)
                {
                    if (customer != null && customer.SendToHeidi == true)
                    {
                        log.Information("Working on Customer {Customer}", customer.CustomerNumber);
                        List<HeatDevice> devices = await centralClient.GetHeatDevicesForCustomer(customer.Id);

                        if (devices != null)
                        {
                            allDevices.AddRange(devices);
                        }
                        else
                        {
                            log.Debug("No HeatDevices found for Customer {Customer}", customer.Id);
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            log.Error(e, "Error during getting HeatDevices for Export");
        }

        return allDevices;
    }

    public async Task<byte[]> ExportForDay(DateTime date)
    {
        try
        {
            var requestedLocalDate = date.Date;
            HashSet<string> exportedSerialNumbers = new(StringComparer.OrdinalIgnoreCase);
            List<ExportMeasurementItem> exportMeasurements = new();
            ExcelPackage.License.SetNonCommercialPersonal("My Name");

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Export");
            var properties = typeof(ExportRow)
                .GetProperties()
                .Where(p => p.GetCustomAttribute<ExcelHeaderAttribute>() != null)
                .ToList();

            for (int col = 0; col < properties.Count; col++)
            {
                var attr = properties[col].GetCustomAttribute<ExcelHeaderAttribute>();
                ws.Cells[1, col + 1].Value = attr?.HeaderName ?? properties[col].Name;
                ws.Cells[1, col + 1].Style.Font.Bold = true;
            }

            int row = 2;

            List<Region> regions = await centralClient.GetRegions();
            Dictionary<int, Region> regionDictionary = regions.ToDictionary(x => x.Id, x => x);

            List<Customer> customers = await centralClient.GetCustomersForHeidi();

            if (customers != null)
            {
                foreach (Customer customer in customers)
                {
                    if (customer != null && customer.SendToHeidi == true)
                    {
                        log.Information("Working on Customer {Customer}", customer.CustomerNumber);

                        List<HeatDevice> devices = await centralClient.GetHeatDevicesForCustomer(customer.Id);

                        if (devices != null)
                        {
                            foreach (HeatDevice device in devices)
                            {
                                if (regionDictionary.ContainsKey(device.FK_Region))
                                {
                                    Region Region = regionDictionary[device.FK_Region];

                                    HeatMeasurement measurement = await persistenceClient.GetMeasurementForDay(
                                        Region,
                                        device.DatabaseName,
                                        requestedLocalDate
                                    );

                                    if (measurement != null)
                                    {
                                        DateTime measurementLocalDateTime = measurement.CreationDate.DateTime;

                                        if (measurementLocalDateTime.Date != requestedLocalDate)
                                        {
                                            log.Debug(
                                                "Skipping measurement for Device {DeviceID}: requested {RequestedDate}, measurement local date {MeasurementDate}",
                                                device.DeviceID,
                                                requestedLocalDate,
                                                measurementLocalDateTime.Date
                                            );
                                            continue;
                                        }
                                        exportMeasurements.Add(new ExportMeasurementItem
                                        {
                                            CustomerNumber = customer.CustomerNumber,
                                            DeviceId = device.DeviceID,
                                            MeasurementLocalDateTime = measurementLocalDateTime,
                                            Measurement = measurement
                                        });
                                    }
                                    else
                                    {
                                        log.Debug("No measurement found for Device {DeviceID} on {Date}", device.DeviceID, date);
                                    }
                                }
                                else
                                {
                                    log.Warning("Region {Region} not found in List", device.FK_Region);
                                }
                            }
                        }
                        else
                        {
                            log.Debug("No HeatDevices found for Customer {Customer}", customer.Id);
                        }
                    }
                }
            }

            foreach (ExportMeasurementItem item in exportMeasurements)
            {
                ExportRow exportRow = new ExportRow();
                exportRow.CustomerNumber = item.CustomerNumber;
                exportRow.DeviceEui = item.DeviceId;
                exportRow.DateTime = item.MeasurementLocalDateTime;
                exportRow.Energy = Convert.ToInt64(item.Measurement.Energy) / 1000;
                exportRow.Volume = item.Measurement.Volume;
                exportedSerialNumbers.Add(item.DeviceId);

                for (int col = 0; col < properties.Count; col++)
                {
                    var prop = properties[col];
                    var value = prop.GetValue(exportRow);

                    ws.Cells[row, col + 1].Value = value;

                    if (prop.PropertyType == typeof(DateTime))
                    {
                        ws.Cells[row, col + 1].Style.Numberformat.Format =
                            "dd.MM.yyyy HH:mm:ss";
                    }
                }

                row++;
            }

            ws.Cells.AutoFitColumns();

            log.Information(
                "Export for {Date} completed with {SerialNumberCount} exported serial numbers",
                requestedLocalDate,
                exportedSerialNumbers.Count
            );

            return package.GetAsByteArray();
        }
        catch (Exception e)
        {
            log.Error(e, "Error during Export for Day");
        }

        return null;
    }

    public async Task<byte[]> ExportForInterval(
        DateTimeOffset from,
        DateTimeOffset to,
        string interval
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(interval);
        if (from >= to)
        {
            throw new ArgumentException("'from' must be earlier than 'to'.", nameof(to));
        }

        try
        {
            ExcelPackage.License.SetNonCommercialPersonal("My Name");

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Export");
            var properties = typeof(IntervalExportRow)
                .GetProperties()
                .Where(p => p.GetCustomAttribute<ExcelHeaderAttribute>() != null)
                .ToList();

            for (int col = 0; col < properties.Count; col++)
            {
                var attr = properties[col].GetCustomAttribute<ExcelHeaderAttribute>();
                ws.Cells[1, col + 1].Value = attr?.HeaderName ?? properties[col].Name;
                ws.Cells[1, col + 1].Style.Font.Bold = true;
            }

            List<IntervalExportMeasurementItem> exportMeasurements = new();
            List<Region> regions = await centralClient.GetRegions();
            Dictionary<int, Region> regionDictionary = regions.ToDictionary(x => x.Id, x => x);
            List<Customer> customers = await centralClient.GetCustomersForHeidi();

            if (customers != null)
            {
                foreach (Customer customer in customers)
                {
                    if (customer == null || customer.SendToHeidi != true)
                    {
                        continue;
                    }

                    log.Information("Working on Customer {Customer}", customer.CustomerNumber);
                    List<HeatDevice> devices = await centralClient.GetHeatDevicesForCustomer(customer.Id);

                    if (devices == null)
                    {
                        log.Debug("No HeatDevices found for Customer {Customer}", customer.Id);
                        continue;
                    }

                    foreach (HeatDevice device in devices)
                    {
                        if (
                            !regionDictionary.TryGetValue(device.FK_Region, out Region? region)
                            || region == null
                        )
                        {
                            log.Warning("Region {Region} not found in List", device.FK_Region);
                            continue;
                        }

                        List<IntervalMeasurementValue> measurements =
                            await persistenceClient.GetIntervalMeasurements(
                                region,
                                device.DatabaseName,
                                interval,
                                from,
                                to
                            );

                        if (measurements == null || measurements.Count == 0)
                        {
                            log.Debug(
                                "No interval measurements found for Device {DeviceID} from {From} to {To}",
                                device.DeviceID,
                                from,
                                to
                            );
                            continue;
                        }

                        foreach (IntervalMeasurementValue measurement in measurements)
                        {
                            exportMeasurements.Add(new IntervalExportMeasurementItem
                            {
                                CustomerNumber = customer.CustomerNumber,
                                DeviceId = device.DeviceID,
                                Measurement = measurement
                            });
                        }
                    }
                }
            }

            int row = 2;
            foreach (IntervalExportMeasurementItem item in exportMeasurements)
            {
                IntervalExportRow exportRow = new()
                {
                    CustomerNumber = item.CustomerNumber,
                    DeviceEui = item.DeviceId,
                    Bucket = item.Measurement.Bucket.DateTime,
                    Time = item.Measurement.Time.DateTime,
                    PowerAverage = item.Measurement.PowerAverage,
                    PowerSum = item.Measurement.PowerSum,
                    FlowAverage = item.Measurement.FlowAverage,
                    FlowSum = item.Measurement.FlowSum,
                    FlowRunAverage = item.Measurement.FlowRunAverage,
                    ReturnRunAverage = item.Measurement.ReturnRunAverage
                };

                for (int col = 0; col < properties.Count; col++)
                {
                    var prop = properties[col];
                    var value = prop.GetValue(exportRow);

                    ws.Cells[row, col + 1].Value = value;

                    if (prop.PropertyType == typeof(DateTime))
                    {
                        ws.Cells[row, col + 1].Style.Numberformat.Format =
                            "dd.MM.yyyy HH:mm:ss";
                    }
                }

                row++;
            }

            ws.Cells.AutoFitColumns();
            log.Information(
                "Interval export from {From} to {To} with interval {Interval} completed with {MeasurementCount} measurements",
                from,
                to,
                interval,
                exportMeasurements.Count
            );

            return package.GetAsByteArray();
        }
        catch (Exception e)
        {
            log.Error(e, "Error during Interval Export");
            throw;
        }
    }
}
