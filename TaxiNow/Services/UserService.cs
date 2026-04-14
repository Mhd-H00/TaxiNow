using System;
using System.Collections.Generic;
using System.Linq;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;

namespace TaxiNow.Services;



// This class is responsible for users Id generation and repositories 
public class UserService
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Driver> _driverRepository;
    private readonly IRepository<Admin> _adminRepository;


    public UserService(
        IRepository<Customer> customerRepository,
        IRepository<Driver> driverRepository,
        IRepository<Admin> adminRepository)
    {
        _customerRepository = customerRepository;
        _driverRepository = driverRepository;
        _adminRepository = adminRepository;

    }

    public void AddCustomer(string name, string phoneNumber, string email)
    {
        var customers = _customerRepository.GetAll();
        var nextId = GenerateNextCustomerId(customers);

        var customer = new Customer(nextId, name, phoneNumber, email);
        _customerRepository.Add(customer);
    }

    private CustomerId GenerateNextCustomerId(List<Customer> customers)
    {
        // Searching and finding the highest customerId 
        int maxNumber = customers
            .Select(c => c.Id.Value)
            .Where(id => id.StartsWith("C") && int.TryParse(id[1..], out _))
            .Select(id => int.Parse(id[1..]))
            .DefaultIfEmpty(0)
            .Max();

        // Returning highest customerId + 1
        return new CustomerId($"C{(maxNumber + 1):D3}");
    }

    public void AddDriver(string name, string phoneNumber, string email, Gender gender)
    {
        var drivers = _driverRepository.GetAll();
        var nextId = GenerateNextDriverId(drivers);

        var driver = new Driver(nextId, name, phoneNumber, email, gender);
        _driverRepository.Add(driver);
    }

    private DriverId GenerateNextDriverId(List<Driver> drivers)
    {
        // Searching and finding the highest driverId 
        int maxNumber = drivers
            .Select(d => d.Id.Value)
            .Where(id => id.StartsWith("D") && int.TryParse(id[1..], out _))
            .Select(id => int.Parse(id[1..]))
            .DefaultIfEmpty(0)
            .Max();

        // Returning highest driverId + 1
        return new DriverId($"D{(maxNumber + 1):D3}");
    }

    public void AddAdmin(string name, string phoneNumber, string email)
    {
        var admins = _adminRepository.GetAll();
        var nextId = GenerateNextAdminId(admins);

        var admin = new Admin(nextId, name, phoneNumber, email);
        _adminRepository.Add(admin);
    }

    private AdminId GenerateNextAdminId(List<Admin> admins)
    {
        // Searching and finding the highest customerId 
        int maxNumber = admins
            .Select(a => a.Id.Value)
            .Where(id => id.StartsWith("A") && int.TryParse(id[1..], out _))
            .Select(id => int.Parse(id[1..]))
            .DefaultIfEmpty(0)
            .Max();

        // Returning highest adminId + 1
        return new AdminId($"A{(maxNumber + 1):D3}");
    }

    public List<Customer> GetAllCustomers()
    {
        return _customerRepository.GetAll();
    }

    public List<Driver> GetAllDrivers()
    {
        return _driverRepository.GetAll();
    }

    public List<Admin> GetAllAdmins()
    {
        return _adminRepository.GetAll();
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