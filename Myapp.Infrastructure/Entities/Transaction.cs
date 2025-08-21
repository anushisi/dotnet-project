using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Myapp.Infrastructure.Entities
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; } // Reference to User

        [Required]
        [ForeignKey("Category")]
        public int CategoryId { get; set; } // Reference to Category

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; }
        public string? Description { get; set; } // Optional notes

        [Required]
        public string Type { get; set; } // Expense or Income

        public User? User { get; set; } // Navigation Property
        public Category? Category { get; set; } // Navigation Property

        public string CategoryName
        {
            get; set;
        }
    }
}
