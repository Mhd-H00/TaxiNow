using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services.Dummy.User
{   
    public class DriverDummy
    {
        private readonly TaxiService _taxiService;

        public DriverDummy(TaxiService taxiService)
        {
            _taxiService = taxiService;
        }

        public void Create4Drivers()
        {
            // If json file is not empty, no new users will be added 
            if (_taxiService.GetAllDrivers().Count > 0)
                return;

            _taxiService.AddDriver("Per", "91444134", "per@hotmail.com", Gender.Male);
            _taxiService.AddDriver("Jonas", "91554122", "Jonas@hotmail.com", Gender.Male);
            _taxiService.AddDriver("Maria", "91444133", "maria@hotmail.com", Gender.Female);
            _taxiService.AddDriver("Maren", "91444156", "Jonas@hotmail.com", Gender.Female);

        }
    }
}
