namespace ThemisAppeal.Services.Interfaces
{
    public interface IFeeService
    {
        decimal CalculateCourtFee(string caseType, bool isAppeal);
    }
}