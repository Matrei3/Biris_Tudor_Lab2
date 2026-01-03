using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Biris_Tudor_Lab2.Models;

namespace Biris_Tudor_Lab2.Data
{
    public class Biris_Tudor_Lab2Context : DbContext
    {
        public Biris_Tudor_Lab2Context (DbContextOptions<Biris_Tudor_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Biris_Tudor_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Biris_Tudor_Lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Biris_Tudor_Lab2.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Biris_Tudor_Lab2.Models.Author> Authors{ get; set; } = default!;
        public DbSet<Biris_Tudor_Lab2.Models.Order> Order { get; set; } = default!;
    }
}
