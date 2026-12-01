using FWGCentral;

namespace Service;

public interface IExportService
{
    public Task<List<HeatDevice>> GetHeatDevicesForExport();
    public Task<byte[]> ExportForDay(DateTime date);
    public Task<byte[]> ExportForInterval(DateTimeOffset from, DateTimeOffset to, string interval);
}
