using TaxiNow.Interfaces;

namespace TaxiNow.Interfaces
{
    public interface IVehicleCalculator
    {
        decimal CalculatePrice(double distance);
        bool CanTakePassengers(int count);
    }
}
