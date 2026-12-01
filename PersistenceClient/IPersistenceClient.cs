using FWGDataPersistence;

namespace FWGCentral;

public interface IPersistenceClient
{
    public Task<HeatMeasurement> GetMeasurementForDay(Region line, String database, DateTime date);
    public Task<List<IntervalMeasurementValue>> GetIntervalMeasurements(
        Region line,
        string database,
        string interval,
        DateTimeOffset from,
        DateTimeOffset to
    );
}
