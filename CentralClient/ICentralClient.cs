namespace FWGCentral;

public interface ICentralClient
{
    public Task<List<Region>> GetRegions();
    public Task<List<Customer>> GetCustomersForHeidi();
    public Task<List<HeatDevice>> GetHeatDevicesForCustomer(int CustomerID);

}
