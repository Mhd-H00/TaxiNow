using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class DriverService
    {
        private readonly IRepository<Driver> _driverRepository;
        private readonly UserService _userService;
        private readonly Random _random = new Random();

        public DriverService(
            UserService userService,
            IRepository<Driver> driverRepository)
        {
            _driverRepository = driverRepository;
            _userService = userService;
        }


        public List<Driver> GetAvailableDrivers()
        {
            return _driverRepository.GetAll()
                .Where(d => d.IsAvailable &&
                            d.IsOnDuty &&
                            !d.IsBlackListed)
                .ToList();
        }

        public List<Driver> GetAvailableRosaTaxiDrivers()
        {
            return _driverRepository.GetAll()
                .Where(d => d.IsAvailable &&
                            d.IsOnDuty &&
                            !d.IsBlackListed &&
                            d.Gender == Gender.Female &&
                            d.IsPinkTaxiDriver)
                .ToList();
        }
        public Driver? GetDriverById(DriverId id)
        {
            return _driverRepository.GetAll()
                .FirstOrDefault(d => d.Id == id);
        }

        public bool BlackListDriver(DriverId id)
        {
            List<Driver> drivers = _driverRepository.GetAll();
            Driver? driver = drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                throw new InvalidOperationException("Could not find driver");

            if (driver.IsBlackListed)
                return false;

            driver.IsBlackListed = true;
            _driverRepository.SaveAll(drivers);
            return true;
        }


        public bool ActivateDriverAccount(DriverId id)
        {
            List<Driver> drivers = _driverRepository.GetAll();
            Driver? driver = drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                throw new InvalidOperationException("Could not find driver");

            if (driver.IsActiveAccount)
                return false;

            driver.IsActiveAccount = true;
            _driverRepository.SaveAll(drivers);
            return true;
        }

        public bool DeactivateDriverAccount(DriverId id)
        {
            List<Driver> drivers = _driverRepository.GetAll();
            Driver? driver = drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                throw new InvalidOperationException("Could not find driver");

            if (!driver.IsActiveAccount)
                return false;

            driver.IsActiveAccount = false;
            _driverRepository.SaveAll(drivers);
            return true;
        }

        public void SetDriverAvailability(DriverId id, bool isAvailable)
        {
            List<Driver> drivers = _driverRepository.GetAll();
            Driver? driver = drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                throw new InvalidOperationException("Could not find driver");

            driver.IsAvailable = isAvailable;
            _driverRepository.SaveAll(drivers);
        }

        public void StartAllDriversWorkingDay()
        {
            List<Driver> drivers = _driverRepository.GetAll();

            foreach (var driver in drivers)
            {
                driver.StartWorkDay();
            }

            _driverRepository.SaveAll(drivers);
        }

        // Used temporary to determine which driver that is closest to customer. Implmented in SearchAndBookingApp.
        public Driver? GetRandomAvailableDriver()
        {
            var availableDrivers = _driverRepository.GetAll()
                .Where(d => d.IsAvailable)
                .ToList();

            if (availableDrivers.Count == 0)
            {
                return null;
            }

            int index = _random.Next(availableDrivers.Count);
            return availableDrivers[index];
        }
    }
}