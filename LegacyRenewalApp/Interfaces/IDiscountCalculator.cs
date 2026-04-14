using LegacyRenewalApp.Models;

namespace LegacyRenewalApp.Interfaces
{
    public interface IDiscountCalculator
    {
        (decimal Amount, string Notes) CalculateDiscounts(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints);
    }
}