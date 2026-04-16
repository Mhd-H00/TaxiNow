using System;
using TaxiNow.Enums;

namespace TaxiNow.Interfaces
{
    public interface ISafetyCheck
    {
        bool PerformCheck();
        string GetCheckResult();
        DateTime Timestamp { get; }
        VerificationStatus Status { get; }
    }
}