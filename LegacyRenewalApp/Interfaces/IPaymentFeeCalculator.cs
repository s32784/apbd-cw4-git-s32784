namespace LegacyRenewalApp.Interfaces
{
    public interface IPaymentFeeCalculator
    {
        decimal CalculatePaymentFee(decimal amount, string paymentMethod);
    }
}