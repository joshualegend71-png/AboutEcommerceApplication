using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public byte[] RowVersion { get; private set; } // Concurrency token

        private Product() { }

        public Product(string name, string description, decimal price, int stock)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stock;
        }

        public void ReduceStock(int quantity)
        {
            if (quantity > StockQuantity)
                throw new DomainException("Insufficient stock");

            StockQuantity -= quantity;
        }
    }
}
