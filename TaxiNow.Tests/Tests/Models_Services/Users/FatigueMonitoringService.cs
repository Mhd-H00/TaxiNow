using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Models;
using TaxiNow.Repositories;
using TaxiNow.Services;

namespace TaxiNow.Tests.UnitTests.Services
{
    public class FatigueMonitorServiceTests
    {
        [Theory]
        [InlineData(5.0, FatigueLevel.Normal)]
        [InlineData(6.5, FatigueLevel.Warning)]
        [InlineData(8.5, FatigueLevel.Critical)]
        [InlineData(10.5, FatigueLevel.Blocked)]
        public void CheckDriverFatigue_ReturnsExpectedLevel_BasedOnHoursOnDuty(
            double hoursOnDuty,
            FatigueLevel expecctedLevel)
        {
            // Arrange
            var driver = new Driver(
                new DriverId("D001"), 
                "Kristian",
                "91544145",
                "kristian-spikke@hotmail.com",
                Enums.Gender.Male);

            var endOfWorkDay = DateTime.Now;
            driver.IsOnDuty = true;
            driver.EndOfWorkDay = endOfWorkDay;
            driver.StartOfWorkDay = endOfWorkDay.AddHours(-hoursOnDuty);

            string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data", " CheckDriverFatigue");

            var driverRepo = new JsonRepository<Driver>(
                Path.Combine(dataFolder, "driver.json"));
            var customerRepo = new JsonRepository<Customer>(
                Path.Combine(dataFolder, "customers.json"));
            var adminRepo = new JsonRepository<Admin>(
                Path.Combine(dataFolder, "admin.json"));

            driverRepo.Add(driver);

            var userService = new UserService(customerRepo, driverRepo, adminRepo);
            var driverService = new DriverService(userService, driverRepo);
            var fatigueMonitorService = new FatigueMonitoringService(driverService);

            // Act
            var result = fatigueMonitorService.CheckDriverFatigue(driver);

            // Assert
            Assert.Equal(expecctedLevel, result);
        }
    }
}
