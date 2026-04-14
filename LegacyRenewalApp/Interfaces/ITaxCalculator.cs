namespace LegacyRenewalApp.Interfaces
{
    public interface ITaxCalculator
    {
        decimal GetTaxRate(string country);
    }
}