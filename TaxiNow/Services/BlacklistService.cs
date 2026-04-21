using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
 
namespace TaxiNow.Services
{
    public class BlacklistService
    {
        private List<BlacklistRequest> _requests
            = new List<BlacklistRequest>();
        private readonly IRepository<Customer> _customerRepository;
        private readonly string _dataPath;
        private int _nextId = 1;
        private const int RequiredFlagsForBlacklist = 2;
 
        public BlacklistService(
            IRepository<Customer> customerRepository,
            string dataPath = "Data")
        {
            _customerRepository = customerRepository;
            _dataPath = dataPath;
        }
 
        public BlacklistRequest FlagCustomer(
            Driver driver,
            Customer customer,
            string reason)
        {
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
 
            bool alreadyFlagged = _requests.Any(r =>
                r.ReportedByDriverId.Equals(driver.Id) &&
                r.ReportedCustomerId.Equals(customer.Id) &&
                r.Status == BlacklistRequestStatus.Pending);
 
            if (alreadyFlagged)
            {
                Console.WriteLine(
                    $"⚠️  You have already flagged {customer.Name}.");
                return _requests.First(r =>
                    r.ReportedByDriverId.Equals(driver.Id) &&
                    r.ReportedCustomerId.Equals(customer.Id));
            }
 
            var request = new BlacklistRequest(
                _nextId++,
                driver.Id,
                driver.Name,
                customer.Id,
                customer.Name,
                reason);
 
            _requests.Add(request);
 
            Console.WriteLine($"\n✓ Customer {customer.Name} flagged.");
            Console.WriteLine($"  Reason: {reason}");
 
            CheckAndNotifyAdmin(customer);
            SaveToJson();
 
            return request;
        }
 
        private void CheckAndNotifyAdmin(Customer customer)
        {
            int flagCount = _requests.Count(r =>
                r.ReportedCustomerId.Equals(customer.Id) &&
                r.Status == BlacklistRequestStatus.Pending);
 
            if (flagCount >= RequiredFlagsForBlacklist)
            {
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine("║      ⚠️  ADMIN NOTIFICATION           ║");
                Console.WriteLine("╠══════════════════════════════════════╣");
                Console.WriteLine($"║ Customer: {customer.Name,-28}║");
                Console.WriteLine($"║ Flags:    {flagCount,-28}║");
                Console.WriteLine("║ Action:   Review blacklist request   ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.WriteLine(
                    "\n🔔 Admin has been notified to review this case.");
            }
        }
 
        public bool ConfirmBlacklist(int requestId,
            Admin admin, Customer customer)
        {
            if (admin == null)
                throw new ArgumentNullException(nameof(admin));
 
            if (!admin.CanManageCustomers)
            {
                Console.WriteLine(
                    "❌ You do not have permission to blacklist customers.");
                return false;
            }
 
            var pendingRequests = _requests
                .Where(r =>
                    r.ReportedCustomerId.Equals(customer.Id) &&
                    r.Status == BlacklistRequestStatus.Pending)
                .ToList();
 
            if (!pendingRequests.Any())
            {
                Console.WriteLine(
                    "❌ No pending blacklist requests found.");
                return false;
            }
 
            foreach (var request in pendingRequests)
            {
                request.Status = BlacklistRequestStatus.Confirmed;
                request.ResolvedAt = DateTime.UtcNow;
                request.ResolvedByAdminId = admin.Id.ToString();
            }
 
            var customers = _customerRepository.GetAll();
            var target = customers
                .FirstOrDefault(c => c.Id.Equals(customer.Id));
 
            if (target is not null)
            {
                target.Blacklist();
                _customerRepository.SaveAll(customers);
            }
 
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║      🚫 CUSTOMER BLACKLISTED!         ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine($"║ Customer: {customer.Name,-28}║");
            Console.WriteLine($"║ Admin:    {admin.Name,-28}║");
            Console.WriteLine($"║ Time:     {DateTime.UtcNow:dd.MM.yyyy HH:mm,-28}║");
            Console.WriteLine("║ Result:   Cannot book trips anymore  ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
 
            SaveToJson();
            return true;
        }
 
        public bool RejectBlacklist(int requestId,
            Admin admin, Customer customer)
        {
            if (!admin.CanManageCustomers)
            {
                Console.WriteLine(
                    "❌ You do not have permission.");
                return false;
            }
 
            var pendingRequests = _requests
                .Where(r =>
                    r.ReportedCustomerId.Equals(customer.Id) &&
                    r.Status == BlacklistRequestStatus.Pending)
                .ToList();
 
            foreach (var request in pendingRequests)
            {
                request.Status = BlacklistRequestStatus.Rejected;
                request.ResolvedAt = DateTime.UtcNow;
                request.ResolvedByAdminId = admin.Id.ToString();
            }
 
            Console.WriteLine($"\n✓ Blacklist request rejected for " +
                $"{customer.Name}.");
 
            SaveToJson();
            return true;
        }
 
        public List<BlacklistRequest> GetPendingRequests()
        {
            return _requests
                .Where(r => r.Status == BlacklistRequestStatus.Pending)
                .OrderByDescending(r => r.ReportedAt)
                .ToList();
        }
 
        public List<BlacklistRequest> GetRequestsByCustomer(
            CustomerId customerId)
        {
            return _requests
                .Where(r => r.ReportedCustomerId.Equals(customerId))
                .OrderByDescending(r => r.ReportedAt)
                .ToList();
        }
 
        public List<BlacklistRequest> GetRequestsByDriver(
            DriverId driverId)
        {
            return _requests
                .Where(r => r.ReportedByDriverId.Equals(driverId))
                .OrderByDescending(r => r.ReportedAt)
                .ToList();
        }
 
        public int GetFlagCount(CustomerId customerId)
        {
            return _requests.Count(r =>
                r.ReportedCustomerId.Equals(customerId) &&
                r.Status == BlacklistRequestStatus.Pending);
        }
 
        public void ShowPendingRequests()
        {
            Console.WriteLine("\n=== PENDING BLACKLIST REQUESTS ===\n");
 
            var pending = GetPendingRequests();
 
            if (!pending.Any())
            {
                Console.WriteLine("✅ No pending blacklist requests.");
                return;
            }
 
            foreach (var request in pending)
            {
                int totalFlags = GetFlagCount(request.ReportedCustomerId);
                Console.WriteLine(request.ToString());
                Console.WriteLine($"  Total flags for this customer: " +
                    $"{totalFlags}/{RequiredFlagsForBlacklist}");
                Console.WriteLine();
            }
        }
 
        public void ShowAllRequests()
        {
            Console.WriteLine("\n=== ALL BLACKLIST REQUESTS ===\n");
 
            if (!_requests.Any())
            {
                Console.WriteLine("No blacklist requests recorded.");
                return;
            }
 
            var grouped = _requests
                .GroupBy(r => r.CustomerName)
                .OrderBy(g => g.Key);
 
            foreach (var group in grouped)
            {
                Console.WriteLine($"\n── {group.Key} ──────────────────────");
                foreach (var req in group
                    .OrderByDescending(r => r.ReportedAt))
                    Console.WriteLine($"  {req}");
            }
        }
 
        public void ShowDriverFlagHistory(DriverId driverId)
        {
            Console.WriteLine("\n=== YOUR FLAG HISTORY ===\n");
 
            var history = GetRequestsByDriver(driverId);
 
            if (!history.Any())
            {
                Console.WriteLine("You have not flagged any customers.");
                return;
            }
 
            foreach (var req in history)
                Console.WriteLine(req.ToString());
        }
 
        private void SaveToJson()
        {
            try
            {
                Directory.CreateDirectory(_dataPath);
                string path = Path.Combine(
                    _dataPath, "blacklist_requests.json");
 
                var data = _requests.Select(r => new
                {
                    r.Id,
                    DriverId = r.ReportedByDriverId.ToString(),
                    r.ReportedByDriverName,
                    CustomerId = r.ReportedCustomerId.ToString(),
                    r.CustomerName,
                    r.Reason,
                    r.ReportedAt,
                    Status = r.Status.ToString(),
                    r.ResolvedAt,
                    r.ResolvedByAdminId
                });
 
                File.WriteAllText(path,
                    JsonSerializer.Serialize(data,
                        new JsonSerializerOptions
                        { WriteIndented = true }));
 
                Console.WriteLine("💾 Blacklist requests saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"⚠️  Could not save requests: {ex.Message}");
            }
        }
    }
}