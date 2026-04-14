namespace LegacyRenewalApp.Interfaces
{
    public interface ISupportFeeCalculator
    {
        decimal CalculateSupportFee(string planCode, bool includePremiumSupport);
    }
}