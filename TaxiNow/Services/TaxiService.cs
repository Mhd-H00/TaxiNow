using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services;

public class TaxiService
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Driver> _driverRepository;
    private readonly IRepository<Ride> _rideRepository;


    public TaxiService(
        IRepository<Customer> customerRepository,
        IRepository<Driver> driverRepository,
        IRepository<Ride> rideRepository)
    {
        _customerRepository = customerRepository;
        _driverRepository = driverRepository;
        _rideRepository = rideRepository;
    }

    public void AddCustomer(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        _customerRepository.Add(customer);
    }

    public void AddDriver(Driver driver)
    {
        if (driver == null)
            throw new ArgumentNullException(nameof(driver));

        _driverRepository.Add(driver);
    }

    public List<Customer> GetAllCustomers()
    {
        return _customerRepository.GetAll();
    }

    public List<Driver> GetAllDrivers()
    {
        return _driverRepository.GetAll();
    }

    public List<Driver> GetAvailableDrivers()
    {
        return _driverRepository
            .GetAll()
            .Where(driver => driver.CanAcceptRide())
            .ToList();
    }
}