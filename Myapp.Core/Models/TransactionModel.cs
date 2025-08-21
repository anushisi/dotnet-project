namespace Myapp.Core.Models
{
    public class TransactionModel
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CategoryId { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public string? Description { get; set; }

        public string Type { get; set; } = "Expense";

        public UserModel? User { get; set; }

        public CategoryModel? Category { get; set; }

        public string CategoryName { get; set; }



    }
}
