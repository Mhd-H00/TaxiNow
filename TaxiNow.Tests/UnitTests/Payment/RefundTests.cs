using System;
using TaxiNow.Enums;
using TaxiNow.Models;
using TaxiNow.Services;
using Xunit;

namespace TaxiNow.Tests.UnitTests.Services
{
    public class RefundTests
    {
        private readonly RPARefundService _rpa;
        private readonly CustomerId _customerId;
        private readonly BookingId _bookingId;

        public RefundTests()
        {
            _rpa = new RPARefundService();
            CustomerId.TryParse("C001", out _customerId);
            BookingId.TryParse("B001", out _bookingId);
        }

        private RefundRequest CreateRequest(
            double estimated, double actual)
        {
            return new RefundRequest(
                1, _customerId, _bookingId,
                estimated, actual,
                "evidence/receipt.jpg");
        }

        [Fact]
        public void Refund_PriceNotHigher_Rejected()
        {
            // Arrange
            var request = CreateRequest(100, 90);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(RefundStatus.Rejected, request.Status);
        }

        [Fact]
        public void Refund_Over20Percent_FullApproval()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(RefundStatus.ApprovedFull, request.Status);
        }

        [Fact]
        public void Refund_Between10And20Percent_PartialApproval()
        {
            // Arrange
            var request = CreateRequest(100, 115);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(RefundStatus.ApprovedPartial, request.Status);
        }

        [Fact]
        public void Refund_Over50Percent_Escalated()
        {
            // Arrange
            var request = CreateRequest(100, 160);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(RefundStatus.Escalated, request.Status);
        }

        [Fact]
        public void Refund_MarkedAsRPAProcessed()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.True(request.ProcessedByRPA);
        }

        [Fact]
        public void Refund_PriceDifference_CalculatedCorrectly()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            double diff = request.PriceDifference;

            // Assert
            Assert.Equal(30.0, diff);
        }

        [Fact]
        public void Refund_PriceDifferencePercent_CalculatedCorrectly()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            double diffPercent = request.PriceDifferencePercent;

            // Assert
            Assert.Equal(30.0, diffPercent);
        }

        [Fact]
        public void Refund_FullApproval_CorrectAmount()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(30.0, request.ApprovedRefundAmount);
        }

        [Fact]
        public void Refund_PartialApproval_CorrectAmount()
        {
            // Arrange
            var request = CreateRequest(100, 115);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.Equal(7.5, request.ApprovedRefundAmount);
        }

        [Fact]
        public void Refund_DecisionReason_NotNullAfterProcessing()
        {
            // Arrange
            var request = CreateRequest(100, 130);

            // Act
            _rpa.ProcessRefund(request);

            // Assert
            Assert.NotNull(request.DecisionReason);
            Assert.NotEmpty(request.DecisionReason);
        }
    }
}