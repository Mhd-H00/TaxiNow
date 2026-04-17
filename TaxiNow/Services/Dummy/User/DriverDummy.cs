using System;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services.Dummy.User
{
    public class DriverDummy
    {
        private readonly UserService _userService;
        private readonly DriverService _driverService;

        public DriverDummy(UserService userService, DriverService driverService)
        {
            _userService = userService;
            _driverService = driverService;
        }

        public void Create4Drivers()
        {
            // If json file is not empty, no new users will be added 
            if (_userService.GetAllDrivers().Count > 0)
                return;

            _userService.AddDriver("Per", "91444134", "per@hotmail.com", Gender.Male);
            _userService.AddDriver("Jonas", "91554122", "Jonas@hotmail.com", Gender.Male);
            _userService.AddDriver("Maria", "91444133", "maria@hotmail.com", Gender.Female);
            _userService.AddDriver("Maren", "91444156", "maren@hotmail.com", Gender.Female);

        }
    }


}
