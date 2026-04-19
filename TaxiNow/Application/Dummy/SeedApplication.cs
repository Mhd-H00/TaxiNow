using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Services.Dummy;
using TaxiNow.Services;

namespace TaxiNow.Application.Dummy
{
    public class SeedApplication
    {
        private readonly VehicleDummy _dummyVehicle;

        // Users
        private readonly AdminDummy _adminDummy;
        private readonly CustomerDummy _customerDummy;
        private readonly DriverDummy _driverDummy;
        private readonly VehicleDummy _vehicleDummy;

        // Services
        private readonly DriverService _driverService;

        public SeedApplication(
            AdminDummy adminDummy,
            CustomerDummy customerDummy,
            DriverDummy driverDummy,
            VehicleDummy vehicleDummy,
            DriverService driverService)
        {
            _adminDummy = adminDummy;
            _customerDummy = customerDummy;
            _driverDummy = driverDummy;
            _vehicleDummy = vehicleDummy;
            _driverService = driverService;
        }

        // Creating users if they not already exists
        public void EnrichWithAllDummy()
        {

            // Creating users
            _adminDummy.Create4Admins();
            _customerDummy.Create4Customers();
            _driverDummy.Create4Drivers();

            // Make all dummy drivers available and start their workday
            _driverService.StartAllDriversWorkingDay();

            // Creating vehicles
            _vehicleDummy.CreateDummyVehicle();


        }
    }
}
