using System;

using TaxiNow.Enums;

using TaxiNow.Models;
 
namespace TaxiNow.Models

{

    public enum TripOfferResponse { Pending, Accepted, Rejected, Expired }
 
    public class TripOffer

    {

        public int Id { get; set; }

        public BookingId BookingId { get; set; }

        public DriverId DriverId { get; set; }

        public DateTime OfferedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public TripOfferResponse Response { get; set; } = TripOfferResponse.Pending;

        public DateTime? RespondedAt { get; set; }

        public int TimeoutSeconds { get; set; } = 30;
 
        public TripOffer(int id, BookingId bookingId, DriverId driverId)

        {

            Id = id;

            BookingId = bookingId;

            DriverId = driverId;

            OfferedAt = DateTime.UtcNow;

            ExpiresAt = DateTime.UtcNow.AddSeconds(TimeoutSeconds);

        }
 
        public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
 
        public TimeSpan TimeRemaining() =>

            ExpiresAt > DateTime.UtcNow

                ? ExpiresAt - DateTime.UtcNow

                : TimeSpan.Zero;

    }

}
 

 