using DAL.UnitOfWork;

namespace Utils
{
    public class ExportSettings : ISettings
    {
        public CentralAPISettings CentralApiSettings { get; set; }
        public PersistenceAPISettings PersistenceApiSettings { get; set; }
        public string LoggerSettings { get; set; }
    }
}
