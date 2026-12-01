using Service.Export;

namespace Service;

public class IntervalExportRow
{
    [ExcelHeader("Kundennummer")]
    public string CustomerNumber { get; set; } = string.Empty;

    [ExcelHeader("Device EUI")]
    public string DeviceEui { get; set; } = string.Empty;

    [ExcelHeader("Bucket")]
    public DateTime Bucket { get; set; }

    [ExcelHeader("Zeit")]
    public DateTime Time { get; set; }

    [ExcelHeader("Power Average")]
    public double PowerAverage { get; set; }

    [ExcelHeader("Power Sum")]
    public double PowerSum { get; set; }

    [ExcelHeader("Flow Average")]
    public double FlowAverage { get; set; }

    [ExcelHeader("Flow Sum")]
    public double FlowSum { get; set; }

    [ExcelHeader("Flow Run Average")]
    public double FlowRunAverage { get; set; }

    [ExcelHeader("Return Run Average")]
    public double ReturnRunAverage { get; set; }
}
