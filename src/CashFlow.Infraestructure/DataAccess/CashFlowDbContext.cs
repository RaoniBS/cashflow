using CashFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace CashFlow.Infraestructure.DataAccess;
internal class CashFlowDbContext : DbContext
{
    public CashFlowDbContext(DbContextOptions options) : base(options)
    {        
    }
    public DbSet<Expense> Expenses { get; set; }

}
