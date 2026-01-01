namespace CashFlow.Application.UseCases.Expenses.Reports.Excel;
public interface IGenerateExpenseReportExcelUseCase
{
    public Task<byte[]> Execute(DateOnly month);
}
