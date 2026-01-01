using CashFlow.Domain.Enums;
using CashFlow.Domain.Reports;
using CashFlow.Domain.Repositories.Expenses;
using ClosedXML.Excel;

namespace CashFlow.Application.UseCases.Expenses.Reports.Excel;
public class GenerateExpenseReportExcelUseCase : IGenerateExpenseReportExcelUseCase
{
    private const string CURRENCY_SYMBOL = "R$";
    private readonly IExpenseReadOnlyRepository _repository;

    public GenerateExpenseReportExcelUseCase(IExpenseReadOnlyRepository repository)
    {
        _repository = repository;
    }
    public async Task<byte[]> Execute(DateOnly month)
    {
        var expenses = await _repository.FilterByMonth(month);
        if (expenses.Count == 0)
        {
            return [];
        }

        using var workbook = new XLWorkbook();

        workbook.Author = "Raoni";
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Tinmes New Roman";

        var worksheet = workbook.Worksheets.Add(month.ToString("Y"));

        var row = 2;
        foreach (var expense in expenses)
        {
            worksheet.Cell(row, 1).Value = expense.Title;
            worksheet.Cell(row, 2).Value = expense.Date;
            worksheet.Cell(row, 3).Value = ConvertPaymentType(expense.PaymentType);

            worksheet.Columns("3").AdjustToContents();

            worksheet.Cell(row, 4).Value = expense.Amount;
            worksheet.Cell(row, 4).Style.NumberFormat.Format = $"-{CURRENCY_SYMBOL} #,##0.00";


            worksheet.Cell(row, 5).Value = expense.Description;

            row++;
        }

        //worksheet.Columns().AdjustToContents();

        var file = new MemoryStream();
        InsertHeader(worksheet);

        workbook.SaveAs(file);

        return file.ToArray();
    }

    private string ConvertPaymentType(PaymentType payment)
    {
        return payment switch
        {
            PaymentType.Cash => "Dinheiro",
            PaymentType.CreditCard => "Cartão de crédito",
            PaymentType.DebitCard => "Cartão de débito",
            PaymentType.ElectronicTransfer => "Transfer~encia eletronica",
            _ => string.Empty,
        };
    }

    private void InsertHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportGenerationMessages.TITLE;
        worksheet.Cell("B1").Value = ResourceReportGenerationMessages.DATE;
        worksheet.Cell("C1").Value = ResourceReportGenerationMessages.PAYMENT_TYPE;
        worksheet.Cell("D1").Value = ResourceReportGenerationMessages.AMOUNT;
        worksheet.Cell("E1").Value = ResourceReportGenerationMessages.DESCRIPTION;

        worksheet.Range("A1:E1").Style.Font.Bold = true;
        worksheet.Range("A1:E1").Style.Fill.BackgroundColor = XLColor.FromHtml("#F5C2B6");

        worksheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell("B1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell("C1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell("E1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        worksheet.Cell("D1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
    }
}
