using Myapp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using System.Transactions;

namespace Myapp.Core.Interfaces
{
    public interface ITransactionRepository
    {


        Task<TransactionModel?> GetByIdAsync(int id);
        Task<IEnumerable<TransactionModel>> GetAllAsync();
        Task<IEnumerable<TransactionModel>> GetByUserIdAsync(int userId);
        Task<TransactionModel> AddAsync(TransactionModel transaction);
        Task<bool> UpdateAsync(TransactionModel transaction);
        Task<bool> DeleteAsync(int id);


    }
}
