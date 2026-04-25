using TaxiNow.Models;

namespace TaxiNow.Tests.UnitTests.Models.Vehicle
{
    public class VehicleTests
    {
        [Fact]
        public void StandardCar_ShouldHaveMax4Passengers()
        {
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            var result = car.MaxPassengers;
            Assert.Equal(4, result);
        }

        [Fact]
        public void SevenSeater_ShouldHaveMax6Passengers()
        {
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX36434");
            var result = car.MaxPassengers;
            Assert.Equal(6, result);
        }

        [Fact]
        public void MiniBus_ShouldHaveMax15Passengers()
        {
            var car = new MiniBus(new DriverId("001"), "Skoda Octavia", "PP73920");
            var result = car.MaxPassengers;
            Assert.Equal(15, result);
        }

        [Fact]
        public void MiniBus_ShouldCost50PerKm()
        {
            var miniBus = new MiniBus(new DriverId("001"), "Skoda Octavia", "PP73920");
            var result = miniBus.CalculatePrice(10);
            Assert.Equal(500, result);
        }

        [Fact]
        public void SevenSeater_ShouldCost35PerKm()
        {
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX36434");
            var result = car.CalculatePrice(10);
            Assert.Equal(350, result);
        }

        [Fact]
        public void StandardCar_ShouldCost25PerKm()
        {
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            var result = car.CalculatePrice(10);
            Assert.Equal(250, result);
        }

        [Fact]
        public void Vehicle_ShouldThrowException_WhenLicensePlateHasInvalidLength()
        {
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            Assert.Throws<ArgumentException>(() => car.LicensePlate = "ABC");
        }

        [Fact]
        public void Vehicle_ShouldThrowException_WhenYearIsNotValid()
        {
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            Assert.Throws<ArgumentException>(() => car.Year = 1790);
        }

        [Fact]
        public void StandardCar_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            var result = car.CanAcceptPassengers(5);
            Assert.False(result);
        }

        [Fact]
        public void SevenSeaterCar_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX43132");
            var result = car.CanAcceptPassengers(7);
            Assert.False(result);
        }

        [Fact]
        public void MiniBus_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            var car = new MiniBus(new DriverId("001"), "Skoda Octavia", "PX43132");
            var result = car.CanAcceptPassengers(16);
            Assert.False(result);
        }

        [Fact]
        public void GetVehicleInfo_ShouldContainAllInfo()
        {
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX43132")
            {
                Color = "Red",
                Year = 2022,
                HasExtraLuggage = true
            };
            var result = car.GetVehicleInfo();
            Assert.Contains("Seven Seater Car", result);
            Assert.Contains("Model: Skoda Octavia", result);
            Assert.Contains("License Plate: PX43132", result);
            Assert.Contains("Color: Red", result);
            Assert.Contains("Year: 2022", result);
            Assert.Contains("Max Passengers: 6", result);
            Assert.Contains("Extra Luggage Space: Yes", result);
        }
    }
}