using Myapp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyApp.Application.Services.Interfaces
{
    public interface ITransactionService
    {

        Task<IEnumerable<TransactionModel>> GetAllTransactionsAsync();
        Task<TransactionModel?> GetTransactionByIdAsync(int id);
        Task<IEnumerable<TransactionModel>> GetTransactionsByUserIdAsync(int userId);
        Task<TransactionModel> CreateTransactionAsync(TransactionModel transaction);
        Task<bool> UpdateTransactionAsync(TransactionModel transaction);
        Task<bool> DeleteTransactionAsync(int id);

    }
}
