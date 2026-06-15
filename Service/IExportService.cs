using FWGCentral;

namespace Service;

public interface IExportService
{
    public Task<List<HeatDevice>> GetHeatDevicesForExport();
    public Task<byte[]> ExportForDay(DateTime date);
}
