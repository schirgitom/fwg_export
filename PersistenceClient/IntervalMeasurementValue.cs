namespace FWGDataPersistence;

public class IntervalMeasurementValue
{
    public DateTimeOffset Bucket { get; set; }
    public DateTimeOffset Time { get; set; }
    public double PowerAverage { get; set; }
    public double PowerSum { get; set; }
    public double FlowAverage { get; set; }
    public double FlowSum { get; set; }
    public double FlowRunAverage { get; set; }
    public double ReturnRunAverage { get; set; }
}
