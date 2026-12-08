using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }

        public string CreaditCardNumber { get; set; }

        public ICollection<Sale> Sales { get; set; }
    }
}
