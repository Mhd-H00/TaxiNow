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
            if (_vehicleRepository.GetAll().Count > 0)
                return;

            var perId = new DriverId("D001");
            var jonasId = new DriverId("D002");
            var mariaId = new DriverId("D003");
            var marenId = new DriverId("D004");

            if (_driverRepository.GetBy(d => d.Id == perId) != null)
                _vehicleRepository.Add(new SevenSeaterCar(perId, "Ford Galaxy", "PP73920"));

            if (_driverRepository.GetBy(d => d.Id == jonasId) != null)
                _vehicleRepository.Add(new MiniBus(jonasId, "Toyota minibus", "PX44223"));

            if (_driverRepository.GetBy(d => d.Id == mariaId) != null)
                _vehicleRepository.Add(new StandardCar(mariaId, "BMW X5", "PP34221"));

            if (_driverRepository.GetBy(d => d.Id == marenId) != null)
                _vehicleRepository.Add(new StandardCar(marenId, "Skoda Fabia", "PP65533"));
        }
    }
}