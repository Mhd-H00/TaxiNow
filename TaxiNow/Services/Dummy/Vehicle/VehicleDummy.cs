using System;
using TaxiNow.Interfaces;
using TaxiNow.Models;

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

            var perId   = new DriverId("D001");
            var jonasId = new DriverId("D002");
            var mariaId = new DriverId("D003");
            var marenId = new DriverId("D004");

            if (_driverRepository.GetBy(d => d.Id == perId) != null)
                _vehicleRepository.Add(new SevenSeaterCar(
                    perId, "Ford Galaxy", "PP73920")
                {
                    Year = 2021,
                    Color = "Silver"
                });

            if (_driverRepository.GetBy(d => d.Id == jonasId) != null)
                _vehicleRepository.Add(new MiniBus(
                    jonasId, "Toyota HiAce", "PX44223")
                {
                    Year = 2022,
                    Color = "White"
                });

            if (_driverRepository.GetBy(d => d.Id == mariaId) != null)
                _vehicleRepository.Add(new StandardCar(
                    mariaId, "BMW X5", "PP34221")
                {
                    Year = 2023,
                    Color = "Black"
                });

            if (_driverRepository.GetBy(d => d.Id == marenId) != null)
                _vehicleRepository.Add(new StandardCar(
                    marenId, "Skoda Fabia", "PP65533")
                {
                    Year = 2022,
                    Color = "Blue"
                });
        }
    }
}