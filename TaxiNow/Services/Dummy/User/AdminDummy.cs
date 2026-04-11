using TaxiNow.Models;
using TaxiNow.Interfaces;

namespace TaxiNow.Services.Dummy.User
{
    public class AdminDummy
    {
        private readonly TaxiService _taxiService;

        public AdminDummy(TaxiService taxiService)
        {
            _taxiService = taxiService;
        }

        public void Create4Admins()
        {
            // If json file is not empty, no new admins will be added 
            if (_taxiService.GetAllAdmins().Count > 0)
                return;

            _taxiService.AddAdmin("Per", "91444134", "per@hotmail.com");
            _taxiService.AddAdmin("Lars", "91443436", "lars@hotmail.com");
            _taxiService.AddAdmin("Lise", "91443451", "lise@hotmail.com");
            _taxiService.AddAdmin("Ole", "91443433", "lars@hotmail.com");
        }
    }
}
