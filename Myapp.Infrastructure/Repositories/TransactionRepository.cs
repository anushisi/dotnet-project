using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Myapp.Core.Interfaces;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities; 
using Myapp.Infrastructure.Persistence;



namespace Myapp.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ExpenseTrackerDbContext _context;
        private readonly IMapper _mapper;

        public TransactionRepository(ExpenseTrackerDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TransactionModel> AddAsync(TransactionModel transactionModel)
        {
            var entity = _mapper.Map<Transaction>(transactionModel); 
            await _context.Transactions.AddAsync(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<TransactionModel>(entity); 
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Transactions.FindAsync(id);
            if (entity == null) return false;

            _context.Transactions.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TransactionModel>> GetAllAsync()
        {
            var entities = await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TransactionModel>>(entities);
        }

        public async Task<TransactionModel?> GetByIdAsync(int id)
        {
            var entity = await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id);


            return entity == null ? null : _mapper.Map<TransactionModel>(entity);




        }

        public async Task<IEnumerable<TransactionModel>> GetByUserIdAsync(int userId)
        {
            var entities = await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TransactionModel>>(entities);
        }

        public async Task<bool> UpdateAsync(TransactionModel transactionModel)
        {
            var entity = _mapper.Map<Transaction>(transactionModel); 
            _context.Transactions.Update(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
