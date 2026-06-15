using DAL.UnitOfWork;

namespace Utils
{
    public interface ISettings
    {
        public CentralAPISettings CentralApiSettings { get; set; }

        public PersistenceAPISettings PersistenceApiSettings { get; set; }

        public String LoggerSettings { get; set; }

    }
}
