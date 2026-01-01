using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CashFlow.Infraestructure.DataAccess.Repositories;
internal class ExpensesRepository : IExpenseReadOnlyRepository, IExpenseWriteOnlyRepository, IExpenseUpdateOnlyRepository
{
    private readonly CashFlowDbContext _dbContext;
    public ExpensesRepository(CashFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(Expense expense) => await _dbContext.Expenses.AddAsync(expense);

    public async Task<bool> Delete(long id)
    {
        var result = await _dbContext.Expenses.FirstOrDefaultAsync(expense => expense.Id == id);
        if(result is null)
        {
            return false;
        }

        _dbContext.Expenses.Remove(result);

        return true;

    }

    public async Task<List<Expense>> GetAll()
    {
        return await _dbContext.Expenses.AsNoTracking().ToListAsync();
    }

    Task<Expense?> IExpenseReadOnlyRepository.GetById(long Id)
    {
        return _dbContext.Expenses.AsNoTracking().FirstOrDefaultAsync(expense => expense.Id == Id);
    }

    Task<Expense?> IExpenseUpdateOnlyRepository.GetById(long Id)
    {
        return _dbContext.Expenses.FirstOrDefaultAsync(expense => expense.Id == Id);
    }

    public void Update(Expense expense)
    {
        _dbContext.Expenses.Update(expense);
    }

    public async Task<List<Expense>> FilterByMonth(DateOnly date)
    {
       return await _dbContext
            .Expenses
            .AsNoTracking()
            .Where(expense => expense.Date.Month == date.Month && expense.Date.Year == date.Year)
            .OrderBy(expense => expense.Date)
            .ToListAsync();
    }
}
