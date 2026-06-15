using Newtonsoft.Json;

namespace FWGDataPersistence;


public class HeatMeasurement
{

    public Double Energy { get; set; }

    public Double Power { get; set; }

    public Double Volume { get; set; }

    public Double Flow { get; set; }

    public Double FlowRun { get; set; }

    public Double ReturnRun { get; set; }

    public String Raw { get; set; }

    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.UtcNow;
}
