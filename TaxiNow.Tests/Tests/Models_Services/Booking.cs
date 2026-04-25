using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;
using TaxiNow.Enums;
using Moq;
using TaxiNow.Interfaces;

namespace TaxiNow.Tests.UnitTests.Models_Services
{
    public class BookingTests
    {

        // Method to help with testing

        private Booking CreateTestBooking()
        {
            var bookingId = new BookingId("B001");
            var customerId = new CustomerId("D001");
            var driverId = new DriverId("C001");

            var booking = new Booking(
                bookingId,
                customerId,
                driverId,
                "Kjæråsen 86b",
                "Grøm Næringspark 23",
                Enums.TaxiType.SevenSeater,
                5
            );

            return booking;

        }


        [Fact]
        public void NewBooking_ReturnsBookingAsExpected()
        {
            // Arrange
            var booking = CreateTestBooking();

            // Assert
            Assert.NotNull(booking);
        }

        [Fact]
        public void BookingService_CreateBooking_StoresCustomerIdToJson()
        {
            string dataFolder = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "CheckBookingData");

            Directory.CreateDirectory(dataFolder);

            string bookingFilePath = Path.Combine(dataFolder, "booking.json");

            try
            {
                if (File.Exists(bookingFilePath))
                    File.Delete(bookingFilePath);

                var bookingRepo = new JsonRepository<Booking>(bookingFilePath);
                var driverRepo = new JsonRepository<Driver>(
                    Path.Combine(dataFolder, "driver.json"));

                var customerRepo = new JsonRepository<Customer>(
                    Path.Combine(dataFolder, "customer.json"));

                var adminRepo = new JsonRepository<Admin>(
                    Path.Combine(dataFolder, "admin.json"));

                var vehicleRepo = new JsonRepository<Vehicle>(
                    Path.Combine(dataFolder, "vehicle.json"));

                var userService = new UserService(
                    customerRepo,
                    driverRepo,
                    adminRepo);

                var driverService = new DriverService(
                    userService,
                    driverRepo);

                var vehicleService = new VehicleService(
                    vehicleRepo,
                    driverRepo);

                var bookingService = new BookingService(
                    bookingRepo,
                    driverService,
                    vehicleService);

                var customerId = new CustomerId("C001");
                var driverId = new DriverId("D001");

                var ole = new Customer(
                    customerId,
                    "Ole",
                    "91244567",
                    "ole@hotmail.com");

                var fredrik = new Driver(
                    driverId,
                    "Fredrik",
                    "91422323",
                    "fredde@hotmail.com",
                    Gender.Male);

                bookingService.CreateBooking(
                    ole,
                    fredrik,
                    "Aalesund",
                    "Drammen",
                    TaxiType.MiniBus);

                var bookingList = bookingRepo.GetAll();

                Assert.Single(bookingList);
                Assert.Equal(customerId, bookingList[0].CustomerId);
            }
            finally
            {
                if (File.Exists(bookingFilePath))
                    File.Delete(bookingFilePath);
            }
        }


        // A simpler test than the version above using Moq library
        [Fact]
        public void BookingService_CreateBooking_StoresCustomerId()
        {
            // Arrange
            var bookingRepoMock = new Mock<IRepository<Booking>>();
            var driverRepoMock = new Mock<IRepository<Driver>>();
            var customerRepoMock = new Mock<IRepository<Customer>>();
            var adminRepoMock = new Mock<IRepository<Admin>>();
            var vehicleRepoMock = new Mock<IRepository<Vehicle>>();

            bookingRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Booking>());

            driverRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Driver>());

            customerRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Customer>());

            adminRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Admin>());

            vehicleRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Vehicle>());

            var userService = new UserService(
                customerRepoMock.Object,
                driverRepoMock.Object,
                adminRepoMock.Object);

            var driverService = new DriverService(
                userService,
                driverRepoMock.Object);

            var vehicleService = new VehicleService(
                vehicleRepoMock.Object,
                driverRepoMock.Object);

            var bookingService = new BookingService(
                bookingRepoMock.Object,
                driverService,
                vehicleService);

            var customerId = new CustomerId("C001");
            var driverId = new DriverId("D001");


            var ole = new Customer(
                customerId,
                "Ole",
                "91244567",
                "ole@hotmail.com");

            var fredrik = new Driver(
                driverId,
                "Fredrik",
                "91422323",
                "fredde@hotmail.com",
                Gender.Male);

            // Act
            bookingService.CreateBooking(
                ole,
                fredrik,
                "Aalesund",
                "Drammen",
                TaxiType.MiniBus);


            // Assert
            bookingRepoMock.Verify(repo =>
                repo.Add(It.Is<Booking>(b =>
                    b.CustomerId == customerId
                )),
                Times.Once);
        }

        [Theory]
        [InlineData(false, BookingStatus.InProgress)]
        [InlineData(false, BookingStatus.Completed)]
        [InlineData(true, BookingStatus.Cancelled)]
        public void Booking_Cancel_ReturnsExpectedResult_BasedOnStatus(
            bool expectedResult, BookingStatus status)
        {
            // Arrange
            var booking = CreateTestBooking();
            booking.Status = status;

            // Act
            var result = booking.Cancel();

            // Assert
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void Booking_Destination_ThrowsExceptionIfNull()
        {
            // Arrange
            var bookingId = new BookingId("B001");
            var customerId = new CustomerId("D001");
            var driverId = new DriverId("C001");

            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new Booking(bookingId, customerId, driverId, "Kjæråsen 22", null!, TaxiType.MiniBus, 10));

        }

        [Fact]
        public void Booking_PickupLocation_ThrowsExceptionIfNull()
        {
            // Arrange
            var bookingId = new BookingId("B001");
            var customerId = new CustomerId("D001");
            var driverId = new DriverId("C001");

            // Act and Assert
            Assert.Throws<ArgumentNullException>(() =>
                new Booking(bookingId, customerId, driverId, null!, "Fuglebakken 5", TaxiType.MiniBus, 10));

        }



        [Fact]
        public void Booking_NumberOfPassengers_ThrowsExceptionIfBelow1()
        {
            // Arrange
            var bookingId = new BookingId("B001");
            var customerId = new CustomerId("D001");
            var driverId = new DriverId("C001");

            // Act and Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Booking(bookingId, customerId, driverId, "Kjæråsen 22", "Fuglebakken5", TaxiType.MiniBus, -1));

        }

        [Fact]
        public void Trip_StartTrip_SetsTripStatusToInProgress()
        {
            // Arrange
            var trip = new Trip();

            // Act
            trip.StartTrip();

            // Assert
            Assert.Equal(TripStatus.InProgress, trip.Status);
        }

        [Fact]
        public void Trip_EndTrip_SetsTripStatusToCompleted()
        {
            var trip = new Trip();
            trip.StartTrip();

            // Act
            trip.EndTrip(500);

            // Assert
            Assert.Equal(TripStatus.Completed, trip.Status);
        }




    }
}
