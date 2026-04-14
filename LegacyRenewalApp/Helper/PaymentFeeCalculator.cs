using LegacyRenewalApp.Interfaces;
using System;

namespace LegacyRenewalApp.Helper
{
    public class PaymentFeeCalculator : IPaymentFeeCalculator
    {
        public decimal CalculatePaymentFee(decimal amount, string paymentMethod)
        {
            decimal rate = paymentMethod switch
            {
                "CARD" => 0.02m,
                "BANK_TRANSFER" => 0.01m,
                "PAYPAL" => 0.035m,
                "INVOICE" => 0m,
                _ => throw new ArgumentException("Unsupported payment method")
            };

            return amount * rate;
        }
    }
}