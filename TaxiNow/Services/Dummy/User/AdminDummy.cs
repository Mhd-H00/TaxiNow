using TaxiNow.Models;
using TaxiNow.Interfaces;

namespace TaxiNow.Services.Dummy.User
{
    public class AdminDummy
    {
        private readonly UserService _userService;

        public AdminDummy(UserService userService)
        {
            _userService = userService;
        }

        public void Create4Admins()
        {
            // If json file is not empty, no new admins will be added 
            if (_userService.GetAllAdmins().Count > 0)
                return;

            _userService.AddAdmin("Jan", "91444134", "per@hotmail.com");
            _userService.AddAdmin("Lars", "91443436", "lars@hotmail.com");
            _userService.AddAdmin("Lise", "91443451", "lise@hotmail.com");
            _userService.AddAdmin("Ole", "91443433", "lars@hotmail.com");
        }
    }
}
