using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Application;
using TaxiNow.Application.Shared;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services
{
    public class CustomerService
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly UserService _userService;

        public CustomerService(
            UserService userService,
            IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
            _userService = userService;
        }
        public bool BlackListDriver(CustomerId id)
        {
            List<Customer> customers = _customerRepository.GetAll();
            Customer? customer = customers.FirstOrDefault(c => c.Id == id);

            if (customer == null)
                throw new InvalidOperationException("Could not find driver");

            if (customer.IsBlackListed)
                return false;

            customer.IsBlackListed = true;
            _customerRepository.SaveAll(customers);
            return true;
        }


    }
}
