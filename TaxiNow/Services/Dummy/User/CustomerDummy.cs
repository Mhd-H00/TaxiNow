using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services.Dummy.User
{
    public class CustomerDummy
    {
        private readonly TaxiService _taxiService;

        public CustomerDummy(TaxiService taxiService)
        {
            _taxiService = taxiService;
        }

        public void Create4Customers()
        {
            // If json file is not empty, no new customers will be added 
            if (_taxiService.GetAllCustomers().Count > 0)
                return;

            _taxiService.AddCustomer("Jon", "91444134", "jon@hotmail.com");
            _taxiService.AddCustomer("Kjetil", "91444177", "hansen@hotmail.com");
            _taxiService.AddCustomer("Vidar", "91444122", "vidar@hotmail.com");
            _taxiService.AddCustomer("Kevin", "91444144", "kjetil@hotmail.com");
        }
    }
}
