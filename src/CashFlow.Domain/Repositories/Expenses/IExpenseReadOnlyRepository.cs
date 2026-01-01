using CashFlow.Domain.Entities;

namespace CashFlow.Domain.Repositories.Expenses;
public interface IExpenseReadOnlyRepository
{
    public Task<List<Expense>> GetAll();

    public Task<Expense?> GetById(long Id);

    public Task<List<Expense>> FilterByMonth (DateOnly date);
}
