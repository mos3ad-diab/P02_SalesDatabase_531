using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }

        [MaxLength(50)]
        [Unicode(true)]
        public string Name { get; set; }

        public double Quantity { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();


    }
}
