using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class DriverService
    {
        private readonly IRepository<Driver> _driverRepository;
        private readonly UserService _userService;

        public DriverService(
            UserService userService,
            IRepository<Driver> driverRepository)
        {
            _driverRepository = driverRepository;
            _userService = userService;
        }


        public void BlackListDriver(DriverId id)
        {

            List<Driver> drivers = _driverRepository.GetAll();
            Driver? driver = drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                throw new InvalidOperationException("Could not find driver");

            driver.Blacklist();
            _driverRepository.SaveAll(drivers);

        }
    }
}
