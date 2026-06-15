using FWGDataPersistence;

namespace FWGCentral;

public interface IPersistenceClient
{
    public Task<HeatMeasurement> GetMeasurementForDay(Region line, String database, DateTime date);
}
