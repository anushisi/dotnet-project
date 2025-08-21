using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;
using Myapp.Infrastructure.Mappings;
using Myapp.Infrastructure.Persistence;
using Myapp.Infrastructure.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Unit_testing
{
    public class TransactionRepositoryTests
    {
        private readonly IMapper _mapper;
        private readonly ExpenseTrackerDbContext _context;
        private readonly TransactionRepository _repository;

        public TransactionRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ExpenseTrackerDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ExpenseTrackerDbContext(options);

            // Substitute IMapper
            _mapper = Substitute.For<IMapper>();

            _repository = new TransactionRepository(_context, _mapper);
        }

        [Fact]
        public async Task AddAsync_ShouldAddTransaction()
        {
            var model = new TransactionModel { UserId = 1, Amount = 100, CategoryName = "Test", Date = DateTime.UtcNow , Type = "expense" };
            var entity = new Transaction { UserId = 1, Amount = 100, CategoryName = "Test", Date = model.Date, Type = "expense" };

            _mapper.Map<Transaction>(model).Returns(entity);
            _mapper.Map<TransactionModel>(entity).Returns(model);

            var result = await _repository.AddAsync(model);

            Assert.NotNull(result);
            Assert.Equal(model.Amount, result.Amount);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenNotFound()
        {
            var result = await _repository.DeleteAsync(999);
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenDeleted()
        {
            var entity = new Transaction { UserId = 1, Amount = 100, CategoryName = "Test", Date = DateTime.UtcNow, Type = "expense" };
            await _context.Transactions.AddAsync(entity);
            await _context.SaveChangesAsync();

            var result = await _repository.DeleteAsync(entity.Id);
            Assert.True(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllTransactions()
        {
            var entity = new Transaction { UserId = 1, Amount = 100, CategoryName = "Test", Date = DateTime.UtcNow, Type = "expense" };
            await _context.Transactions.AddAsync(entity);
            await _context.SaveChangesAsync();

            _mapper.Map<IEnumerable<TransactionModel>>(Arg.Any<IEnumerable<Transaction>>())
                   .Returns(new List<TransactionModel> { new TransactionModel { UserId = 1, Amount = 100 } });

            var result = await _repository.GetAllAsync();

            Assert.NotEmpty(result);
        }



        [Fact]
        public async Task GetByIdAsync_ShouldReturnTransaction_WhenExists()
        {
            // Arrange: Set up in-memory database
            var options = new DbContextOptionsBuilder<ExpenseTrackerDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new ExpenseTrackerDbContext(options);

            // AutoMapper setup
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<TransactionMappingProfile>();
            });
            var mapper = config.CreateMapper();

            var repository = new TransactionRepository(context, mapper);

            // Add user and category
            var user = new User { Id = 1, Username = "Test User", Email = "abc@gmail.com", Password = "abc@123" };
            var category = new Category { Id = 1, Name = "Test Category", Type = "expense" };
            await context.Users.AddAsync(user);
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            // Add transaction
            var transaction = new Transaction
            {
                UserId = user.Id,
                CategoryId = category.Id,
                Amount = 100,
                CategoryName = "Test",
                Date = DateTime.UtcNow,
                Type = "expense"
            };

            await context.Transactions.AddAsync(transaction);
            await context.SaveChangesAsync();
            var transactionId = transaction.Id;

            // Act
            var result = await repository.GetByIdAsync(transactionId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(transactionId, result.Id);
        }
    

[Fact]
        public async Task GetByUserIdAsync_ShouldReturnUserTransactions()
        {
            var entity = new Transaction { UserId = 2, Amount = 200, CategoryName = "Food", Date = DateTime.UtcNow, Type = "expense" };
            await _context.Transactions.AddAsync(entity);
            await _context.SaveChangesAsync();

            _mapper.Map<IEnumerable<TransactionModel>>(Arg.Any<IEnumerable<Transaction>>())
                   .Returns(new List<TransactionModel> { new TransactionModel { UserId = 2, Amount = 200 } });

            var result = await _repository.GetByUserIdAsync(2);

            Assert.All(result, r => Assert.Equal(2, r.UserId));
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateTransaction()
        {
            var model = new TransactionModel { Id = 1, UserId = 1, Amount = 500, CategoryName = "Test", Date = DateTime.UtcNow, Type = "expense" };
            var entity = new Transaction { Id = 1, UserId = 1, Amount = 500, CategoryName = "Test", Date = model.Date, Type = "expense" };

            _mapper.Map<Transaction>(model).Returns(entity);

            _context.Transactions.Add(entity);
            await _context.SaveChangesAsync();

            var result = await _repository.UpdateAsync(model);

            Assert.True(result);
        }
    }
}
