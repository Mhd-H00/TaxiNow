
using TaxiNow.Enums;


namespace TaxiNow.Interfaces
{
    public interface IBookable
    {
        bool Cancel();
        string GetBookingSummary();
    }
}