using Service.Export;

namespace Service;

public class ExportRow
{
    [ExcelHeader("Kundennummer")]
    public String CustomerNumber { get; set; }

    [ExcelHeader("Device EUI")]
    public string DeviceEui { get; set; }

    [ExcelHeader("Zeit")]
    public DateTime DateTime { get; set; }

    [ExcelHeader("Energie")]
    public long Energy { get; set; }

    [ExcelHeader("Volumen")]
    public double Volume { get; set; }
}
