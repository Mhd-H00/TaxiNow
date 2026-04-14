
namespace TaxiNow.Interfaces
{
    public interface IAlertable
    {
        void SendAlert(string message);
        void SendEmergencyAlert();
    }
}
