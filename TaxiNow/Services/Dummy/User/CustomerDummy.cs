using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services.Dummy.User
{
    public class CustomerDummy
    {
        private readonly UserService _userService;

        public CustomerDummy(UserService userService)
        {
            _userService = userService;
        }

        public void Create4Customers()
        {
            // If json file is not empty, no new customers will be added 
            if (_userService.GetAllCustomers().Count > 0)
                return;

            _userService.AddCustomer("Jon", "91444134", "jon@hotmail.com");
            _userService.AddCustomer("Kjetil", "91444177", "hansen@hotmail.com");
            _userService.AddCustomer("Vidar", "91444122", "vidar@hotmail.com");
            _userService.AddCustomer("Kevin", "91444144", "kjetil@hotmail.com");
        }
    }
}
