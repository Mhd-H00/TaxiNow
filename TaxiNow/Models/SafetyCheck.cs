using System;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
 
namespace TaxiNow.Models
{
    public abstract class SafetyCheck : ISafetyCheck
    {
        private int _id;
        private DriverId _driverId;
        private DateTime _timestamp;
        private VerificationStatus _status;
 
        public int Id
        {
            get => _id;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException(
                        "Id must be greater than 0.", nameof(Id));
                _id = value;
            }
        }
 
        public DriverId DriverId
        {
            get => _driverId;
            private set => _driverId = value;
        }
 
        public DateTime Timestamp
        {
            get => _timestamp;
            private set => _timestamp = value;
        }
 
        public VerificationStatus Status
        {
            get => _status;
            protected set => _status = value;
        }
 
        protected SafetyCheck(int id, DriverId driverId)
        {
            Id = id;
            DriverId = driverId;
            Timestamp = DateTime.UtcNow;
            Status = VerificationStatus.Pending;
        }
 
        public abstract bool PerformCheck();
        public abstract string GetCheckResult();
 
        public override string ToString()
        {
            return $"SafetyCheck #{Id} | " +
                   $"Driver: {DriverId} | " +
                   $"Status: {Status} | " +
                   $"Time: {Timestamp:dd.MM.yyyy HH:mm}";
        }
    }
}