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
    private readonly IRepository<Admin> _adminRepository;
    //private readonly IRepository<Ride> _rideRepository;


    public TaxiService(
        IRepository<Customer> customerRepository,
        IRepository<Driver> driverRepository)
        //IRepository<Ride> rideRepository)
    {
        _customerRepository = customerRepository;
        _driverRepository = driverRepository;
        //_rideRepository = rideRepository;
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



    // Attempts to find a costumer with the specified CustomerId in the repository.
    public bool GetCustomerById(CustomerId id, out Customer? customer)
    {
        customer = _customerRepository.GetBy(c => c.Id == id);
        return customer != null;
    }


    // Attempts to find a driver with the specified driverId in the repository.
    public bool GetDriverById(DriverId id, out Driver? driver)
    {
        driver = _driverRepository.GetBy(d => d.Id == id);
        return driver != null;
    }

    // Attempts to find a admin with the specified adminId in the repository.
    public bool GetAdminById(AdminId id, out Admin? admin)
    {
        admin = _adminRepository.GetBy(d => d.Id == id);
        return admin != null;
    }

}