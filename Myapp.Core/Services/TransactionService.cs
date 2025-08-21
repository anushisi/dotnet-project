using Myapp.Core.Models;
using Myapp.Core.Interfaces;
using MyApp.Application.Services.Interfaces;

namespace MyApp.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TransactionModel>> GetAllTransactionsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TransactionModel?> GetTransactionByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TransactionModel>> GetTransactionsByUserIdAsync(int userId)
        {
            return await _repository.GetByUserIdAsync(userId);
        }

        public async Task<TransactionModel> CreateTransactionAsync(TransactionModel transaction)
        {
            return await _repository.AddAsync(transaction);
        }

        public async Task<bool> UpdateTransactionAsync(TransactionModel transaction)
        {
            return await _repository.UpdateAsync(transaction);
        }

        public async Task<bool> DeleteTransactionAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
