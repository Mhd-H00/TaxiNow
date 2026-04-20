using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Repositories;

namespace TaxiNow.Services.Dummy
{
    public class VehicleDummy
    {
        private readonly IRepository<Driver> _driverRepository;
        private readonly IRepository<Vehicle> _vehicleRepository;

        public VehicleDummy(
            IRepository<Driver> driverRepository,
            IRepository<Vehicle> vehicleRepository)
        {
            _driverRepository = driverRepository;
            _vehicleRepository = vehicleRepository;
        }

        public void CreateDummyVehicle()
        {
            // If json file is not empty, no new vehicles will be added 
            if (_vehicleRepository.GetAll().Count > 0)
                return;

            // Finding drivers in repository
            var per = _driverRepository.GetBy(d => d.Id == new DriverId("D001"));
            var jonas = _driverRepository.GetBy(d => d.Id == new DriverId("D002"));
            var maria = _driverRepository.GetBy(d => d.Id == new DriverId("D003"));
            var maren = _driverRepository.GetBy(d => d.Id == new DriverId("D004"));

            // Creating a car assigned to owner Per
            if (per != null)
                _vehicleRepository.Add(new SevenSeaterCar(per, "Ford Galaxy"));

            // Creating a minibus assigned to owner Jonas
            if (jonas != null)
                _vehicleRepository.Add(new MiniBus(jonas, "Toyota minibus"));

            // Creating a standard car assigned to owner Maria
            if (maria != null)
                _vehicleRepository.Add(new StandardCar(maria, "BMW X5"));

            // Creating a standard car assigned to owner Maren
            if (maren != null)
                _vehicleRepository.Add(new StandardCar(maren, "Skoda Fabia"));
        }
    }
}