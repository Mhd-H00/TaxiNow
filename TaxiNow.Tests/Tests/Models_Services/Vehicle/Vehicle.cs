
using TaxiNow.Models;

namespace TaxiNow.Tests.UnitTests.Models.Vehicle
{
    public class VehicleTests
    {
        [Fact]
        public void StandardCar_ShouldHaveMax4Passengers()
        {
            // Arrange
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act
            var result = car.MaxPassengers;

            // Assert
            Assert.Equal(result, 4);
        }

        [Fact]
        public void SevenSeater_ShouldHaveMax6Passengers()
        {
            // Arrange
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX36434");

            // Act
            var result = car.MaxPassengers;

            // Assert
            Assert.Equal(result, 6);
        }

        [Fact]
        public void MiniBus_ShouldHaveMax15Passengers()
        {
            // Arrange
            var car = new MiniBus(new DriverId("001"), "Skoda Octavia", "PP73920");

            // Act
            var result = car.MaxPassengers;

            // Assert
            Assert.Equal(result, 15);
        }


        [Fact]
        public void MiniBus_ShouldCost50PerKm()
        {
            // Arrange
            var miniBus = new MiniBus(new DriverId("001"), "Skoda Octavia", "PP73920");

            // Act
            var result = miniBus.CalculatePrice(10);

            // Assert
            Assert.Equal(result, 500);
        }

        [Fact]
        public void SevenSeater_ShouldCost35PerKm()
        {
            // Arrange
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX36434");

            // Act
            var result = car.CalculatePrice(10);

            // Assert
            Assert.Equal(result, 350);
        }


        [Fact]
        public void StandardCar_ShouldCost25PerKm()
        {
            // Arrange
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act
            var result = car.CalculatePrice(10);

            // Assert
            Assert.Equal(result, 250);
        }

        [Fact]
        public void Vehicle_ShouldThrowException_WhenLicensePlateHasInvalidLength()
        {
            // Arrange
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act & Assert
            Assert.Throws<ArgumentException>(() => car.LicensePlate = "ABC");
        }

        [Fact]
        public void Vehicle_ShouldThrowException_WhenYearIsNotValid()
        {
            // Arrange
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act & Assert
            Assert.Throws<ArgumentException>(() => car.Year = 1790);
        }

        [Fact]
        public void StandardCar_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            // Arrange
            var car = new StandardCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act
            var result = car.CanAcceptPassengers(5);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SevenSeaterCar_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            // Arrange
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act
            var result = car.CanAcceptPassengers(7);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void MiniBus_CanAcceptPassengers_ShouldReturnFalseIfNotAvailableSeats()
        {
            // Arrange
            var car = new MiniBus(new DriverId("001"), "Skoda Octavia", "PX43132");

            // Act
            var result = car.CanAcceptPassengers(16);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void GetVehicleInfo_ShouldContainAllInfo()
        {
            // Arrange
            var car = new SevenSeaterCar(new DriverId("001"), "Skoda Octavia", "PX43132")
            {
                Color = "Red",
                Year = 2022,
                HasExtraLuggage = true
            };

            // Act
            var result = car.GetVehicleInfo();

            // Assert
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
